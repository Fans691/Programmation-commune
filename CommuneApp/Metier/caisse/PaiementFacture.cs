using System;
using JavaCompat;
using CommuneApp.Web.Api;
using Commune = commune.Commune;
using Facture = commerce.Facture;
using static commerce.Outils;

namespace caisse
{
    // Paiement d'une facture, client (vente.Paiement) ou fournisseur (achat.Paiement). Le sens vient de la facture :
    //   reste a payer positif : paiement ;
    //   reste negatif (avoir sur une facture deja payee) : remboursement.
    // Jamais plus que le reste. Plusieurs paiements partiels sont possibles.
    public abstract class PaiementFacture : MouvementCaisse
    {
        private const string AVOIR = "AVOIR";
        // vrai seulement pendant utiliserTropPaye : le mode AVOIR ne se choisit pas dans un formulaire
        private bool avoirEnCours;

        // ================= A DEFINIR (vente, achat) =================

        // sens d'un paiement normal : ENTREE pour une vente, SORTIE pour un achat
        protected abstract string sensPaiement();
        protected abstract string idFacture();
        protected abstract void fixerFacture(string idFacture);
        protected abstract void fixerNature();
        // factures lues dans la vue _FACTURE_LIB (montant_reste a jour)
        protected abstract Facture chargerFacture(string idFacture, Connection c);
        protected abstract Facture[] chercherFactures(string condition, Connection c);

        // ================= UN PAIEMENT =================

        protected override void preparer(Connection c) {
            Facture f = chargerFacture(idFacture(), c);
            if (!f.estValide() || f.estAvoir()) throw new Exception(f.titre() + " : seule une facture validée se paie");
            if (!f.getId_commune().Equals(Caisse.charger(getId_caisse(), c).getId_commune())) throw new Exception("Choisissez une caisse de la commune " + f.getNom_commune());
            double reste = f.getMontant_reste();
            if (reste == 0) throw new Exception(f.titre() + " : elle est déjà soldée");
            if (getMontant() > Math.Abs(reste)) {
                throw new Exception(f.titre() + " : il reste " + ariary(Math.Abs(reste)) + (reste > 0 ? " à payer" : " à rembourser") + ", le montant " + ariary(getMontant()) + " est trop élevé");
            }
            fixerNature();
            setSens(reste > 0 ? sensPaiement() : "ENTREE".Equals(sensPaiement()) ? "SORTIE" : "ENTREE");
            if (avoirEnCours) return;
            if (AVOIR.Equals(getMode_paiement())) throw new Exception("Pour payer avec un avoir, utilisez le bouton « Utiliser l'avoir » de la facture");
            setId_mouvement_lie(null);
            setLibelle((reste > 0 ? "Paiement " : "Remboursement ") + f.getNumero() + " - " + f.nomTiers());
        }

        private PaiementFacture nouveau(Facture f, string idCaisse, double montant) {
            PaiementFacture p = (PaiementFacture) Activator.CreateInstance(GetType());
            p.fixerFacture(f.getId());
            p.setId_caisse(idCaisse);
            p.setMontant(montant);
            return p;
        }

        // paie en especes tout ce qui reste, dans la caisse de la commune (vente au guichet)
        protected void solder(string idFacture, string u, Connection c) {
            Facture f = chargerFacture(idFacture, c);
            if (f.getMontant_reste() <= 0) return;
            nouveau(f, Caisse.deLaCommune(f.getId_commune(), u, c).getId(), f.getMontant_reste()).createObject(u, c);
        }

        // ================= PLUSIEURS FACTURES A LA FOIS =================

        // Un seul versement pour plusieurs factures du meme client ou fournisseur, dans la commune de la caisse :
        // les plus anciennes echeances sont payees d'abord. Parametres : id_caisse, montant, date_mouvement, mode_paiement, reference.
        protected object reglerFactures(string conditionTiers, Parametres p, string u, Connection c) {
            Caisse caisse = Caisse.charger(p.texte("id_caisse"), c);
            Commune.verrouiller(caisse.getId_commune(), c);
            Facture[] factures = chercherFactures(conditionTiers + " and id_commune = '" + sql(caisse.getId_commune()) + "' and montant_reste > 0"
                    + " order by date_echeance, date_facture, id", c);
            double montant = arrondir((decimal) p.nombre("montant", 0)), du = 0;
            foreach (Facture f in factures) du += f.getMontant_reste();
            if (montant <= 0) throw new Exception("Le montant doit être supérieur à 0");
            if (montant > du) throw new Exception("Il reste " + ariary(du) + " à payer dans cette commune : le montant " + ariary(montant) + " est trop élevé");
            int nb = 0;
            foreach (Facture f in factures) {
                if (montant <= 0) break;
                PaiementFacture m = nouveau(f, caisse.getId(), Math.Min(montant, f.getMontant_reste()));
                m.setDate_mouvement(p.date("date_mouvement"));
                m.setMode_paiement(p.texte("mode_paiement"));
                m.setReference(p.texte("reference"));
                m.createObject(u, c);
                montant -= m.getMontant();
                nb++;
            }
            return nb;
        }

        // ================= AVOIR UTILISE SUR UNE AUTRE FACTURE =================

        // Le trop-paye laisse par des avoirs sur d'autres factures du meme tiers paie celle-ci. Pour chaque facture source :
        // deux mouvements lies qui s'equilibrent dans la caisse de la commune (l'argent ne bouge pas, les deux factures si).
        protected object utiliserTropPaye(string idFacture, string conditionTiers, string u, Connection c) {
            Facture f = chargerFacture(idFacture, c);
            Commune.verrouiller(f.getId_commune(), c);
            double reste = chargerFacture(idFacture, c).getMontant_reste();
            if (reste <= 0) throw new Exception(f.titre() + " : il ne reste rien à payer");
            Facture[] sources = chercherFactures(conditionTiers + " and id_commune = '" + sql(f.getId_commune()) + "' and montant_reste < 0 order by date_facture, id", c);
            if (sources.Length == 0) throw new Exception(f.nomTiers() + " n'a pas d'avoir disponible dans la commune " + f.getNom_commune());
            string idCaisse = Caisse.deLaCommune(f.getId_commune(), u, c).getId();
            foreach (Facture source in sources) {
                if (reste <= 0) break;
                double montant = Math.Min(reste, -source.getMontant_reste());
                string libelle = "Avoir utilisé : trop-payé de " + source.getNumero() + " pour " + f.getNumero() + " - " + f.nomTiers();
                // l'entree d'argent d'abord : la caisse ne passe pas en negatif entre les deux
                bool vente = "ENTREE".Equals(sensPaiement());
                PaiementFacture entree = compensation(vente ? f : source, idCaisse, montant, libelle, null);
                entree.createObject(u, c);
                compensation(vente ? source : f, idCaisse, montant, libelle, entree.getId()).createObject(u, c);
                reste -= montant;
            }
            return f.getId();
        }

        private PaiementFacture compensation(Facture f, string idCaisse, double montant, string libelle, string idLie) {
            PaiementFacture m = nouveau(f, idCaisse, montant);
            m.avoirEnCours = true;
            m.setMode_paiement(AVOIR);
            m.setLibelle(libelle);
            m.setId_mouvement_lie(idLie);
            return m;
        }
    }
}
