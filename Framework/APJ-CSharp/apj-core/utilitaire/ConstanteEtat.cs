using JavaCompat;

namespace utilitaire
{
    public class ConstanteEtat
    {
        public const string journalConstatation = "46";
        public const int etatNotificationLue = 2;
        public const int etatNotificationNonLue = 1;
        public const int etatTVAPaye = 8;
        private const int etatPrivilegerRetourRelance = 2;
        private const int etatRadie = 2;
        private const int etatDossierAnnuler = -1;
        private const int etatAnnuler = 0;
        private const int etatEnAttente = 7;
        private const int etatCreer = 1;
        private const int etatMedicamentNonLivre = 1;
        private const int etatMedicamentLivre = 2;
        private const int etatDossierRecue = 2;
        public const int constanteEtatFinaliser = 4;
        private const int etatSituationdroitSuspendue = 8;
        private const int etatSituationdroitBloquer = 9;
        private const int etatCloture = 9;
        private const int etatOvCloture = 9;
        private const int etatTefCloture = 9;
        private const int etatTefRejeter = 10;
        private const int etatRejeter = 10;
        private const int etatObjetRejeter = 10;
        private const int etatRejetSupOp = 10;
        private const int etatObjetValider = 11;
        private const int etatImmoCondamne = 20;
        private const int etatImmoCede = 30;
        private const int etatValider = 11;
        private const int etatValiderSupOp = 11;
        private const int etatValiderSupOv = 11;
        private const int etatValiderSupTef = 11;
        private const int etatEcritureValider = 11;
        private const int etatSituationdroitOK = 11;
        private const int etatOpInclusOvCree = 12;
        private const int etatEcritureGenerer = 15;
        private const int etatEcritureCessionGenerer = 16;
        private const int etatDemandePriseEnChargeDejaPrise = 17;
        private const int etatDemandeConsultationDejaConsulte = 17;
        private const int etatSituationdroitRappel = 18;
        private const int etatOpInclusOvCloture = 19;
        private const int etatTefEnCasOvCloturer = 19;
        private const int etatOpInclusOvRejeter = 20;
        private const int etatTefEnCasOpRejeter = 20;
        private const int etatDnok = 21;
        private const int etatOpInclusOvValide = 21;
        public const int etatExpedition = 21;
        private const int etatTefEnCasOpValider = 21;
        private const int etatFinPlacement = 22;
        private const int etatSituationdroitSuspensionAutoPMD = 28;
        private const int etatTefEnCasOvRejeter = 30;
        private const int etatTefEnCasOvValider = 31;
        private const int etatSituationdroitSuspensionAutoBAF = 38;
        private const int etatTalonDNOk = 41;
        private const int etatTalonVentillationValider = 21;
        private const int etatSituationdroitSuspensionAutoCIE = 48;
        private const int etatPaye = 51;
        private const int etatTefFictif = 61;
        private const int etatEcritureContre = 100;
        private const int etatPensSusp = 8;
        private const int etatDemandeEnvoye = 3;
        private const int etatDemandeRecue = 5;
        private const int etatDemandeVise = 7;
        private const int etatDemandeLivre = 9;
        private const int etatDemandeAccepte = 11;
        private const int etatDemandeLivraisonPrepare = 3;
        private const int etatDemandeLivraisonEnvoye = 5;
        private const int etatDemandeLivraisonRecue = 11;
        public const int etatProforma = 8;
        public const int etatBCTefCreer = 17;
        private const int etatOvInclusTitreValider = 21;
        private const int etatOvInclusTitreRejeter = 20;
        private const int etatOvInclusTitreCree = 12;
        private const int etatOpInclusTitreRejeter = 30;
        private const int etatOpInclusTitreValider = 31;
        private const int etatOpRecuParLeBeneficiaire = 31;
        private const int etatOpMdpEspeceVerifier = 13;
        private const int etatOpMdpEspeceValiderService = 23;
        private const int etatEditionRecalculee = 15;
        private const int etatEditionCloturee = 19;
        private const string changement_indice = "TYD000005";
        private const int etatSTCCreer = 24;
        private const int etatSTCPayer = 34;
        private const int etatRappelGenerer = 44;
        private const int etatDebauche = -2;
        private const string compteTva = "4456100";
        public const int etatValideNonApprouve = 5;
        public const string JournalReportNouveau = "COMP000015";
        private const int etatconsulte = 21;
        public const int etatterminerdocteur = 12;
        public const int niveauinfirmiere = 2;
        public const int niveaudocteur = 3;
        private const int etatReverser = 15;
        private const int etatOpMdpEspeceValiderSup = 33;
        private const int etatOpInclusTitreCreer = 32;
        private const int etatOpRetournee = 41;
        public const int etatOvValideSmsEnvoye = 61;
        private const int etatTefInclusTitreValider = 41;
        private const int etatTefInclusTitreRejeter = 40;
        private const int etatVehiculeDisponible = 0;
        private const int etatVehiculeMaintenance = 1;
        private const int etatVehiculeEnDeplacement = 2;
        private const int etatPlanningEntretienNonRealise = 0;
        private const int etatPlanningEntretienRealise = 1;
        private const int etatImmoRemiseMagasin = 16;
        public const int paiePersonnelDebauche = 12;
        public const int paiePersonnelDeces = 13;
        public const int paiePersonnelDemission = 14;
        public const int paiePersonnelRenvoi = 15;
        public const int paiePersonnelRetraite = 16;
        public const int paiePersonnelSuspension = 17;
        public const int paieRubriqueCreer = 1;
        public const int paieRubriqueValider = 11;
        private static int etatPretretour = 100;
        public const int paieRubriqueAnnuler = 0;
        private const int etatretourner = 16;
        private const int etatReleveConstater = 20;
        private const int etatRDeclarationConstater = 20;
        private const int etatORPaye = 20;
        private const int etatCmViseParDg = 9;
        private const int etatCmViseParDc = 11;
        private const int etatCmEnregistre = 15;
        private const int etatJournalFermer = 15;
        private const int etatGrandLivreDejaRepporte = 15;
        private const int etatDossierRetourne = 8;
        private const int etatTVACloturee = 9;
        private const int etatArchiveDetruiser = 0;
        private const int Etatdispatcher = 12;
        private const int etatNonRecue = -1;
        private const int etatEvalue = 9;
        private const int etatCourrierRetourner = 30;
        private const int etatCourrierRecu = 31;
        private const int etatCourrierEntrant = 21;
        private const int etatCourrierSortant = 20;
        public const int etatOpRepayer = -1;
        public const int etatFormationRealise = 12;
        public const int etatDossierValider = 9;
        public const int etatRenteRadier = 3;
        private const int etatLivreDisponible = 11;
        private const int etatLivreIndisponible = 12;
        private const int etatSupprimer = -11;
        private const int etatCongeDemandeApprouve = 9;
        private const int etatMissionTermine = 21;
        private const int etatMissionApprouve = 9;
        public const int etatChequeVerse = 6;
        public const int etatVerse = 31;
        private const int etatOrdoFait = 12;
        private const int etatFait = 10;
        private const int etatLivraison = 20;
        private const int etatEncoursPayement = 30;
        private const int cloture = 9;
        private const int fait = 10;
        private const int valider = 11;
        private const int payer = 40;
        private const int livrer = 20;
        private const int effectuer = 12;
        private const int etatRembourser = 5;
        private const int etatAnnulerPayer = 6;
        private const int etatACloturer = 8;
        private const int etatALivrer = 12;
        public const string etatreport = "5";
        private const int etatVoarayCuisinier = 10;
        private const int ingdisponible = 11;
        private const int ingindisponible = 1;
        private const int updateEtat = -1;
        private const int enCours = 3;
        private const int payerAvance = 30;
        public const int etatDemandeRechargeCarteValiderSup = 110;
        private const int etatImmoAttribuer = 17;
        private const int etatRejetSupOv = 10;
        public const int etatEnvoye = 21;
        public const int etatRecu = 31;

        public static int getEtatReverser() { return 15; }
        public static int getNiveaudocteur() { return 3; }
        public static int getNiveauinfirmiere() { return 2; }
        public static int getEtatterminerdocteur() { return 12; }
        public static int getEtatconsulte() { return 21; }
        public static string getJournalReportNouveau() { return "COMP000015"; }
        public static string getCompteTVA() { return "4456100"; }
        public static int getEtatDebauche() { return -2; }
        public static int getEtatEditionCloturee() { return 19; }
        public static string getChangement_indice() { return "TYD000005"; }
        public static int getEtatSTCCreer() { return 24; }
        public static int getEtatSTCPayer() { return 34; }
        public static int getEtatOpMdpEspeceVerifier() { return 13; }
        public static int getEtatOpMdpEspeceValiderService() { return 23; }
        public static int getEtatOpMdpEspeceValiderSup() { return 33; }
        public static int getEtatOpRecuParLeBeneficiaire() { return 31; }
        public static int getEtatOpRetournee() { return 41; }
        public static int getEtatOrdoFait() { return 12; }
        public static int getEtatChequeVerse() { return 6; }
        public static int getEtatCourrierRetourner() { return 30; }
        public static int getEtatTVACloturee() { return 9; }
        public static int getEtatCongeDemandeApprouve() { return 9; }
        public static int getEtatMissionApprouve() { return 9; }
        public static int getEtatDossierValider() { return 9; }
        public static int getEtatCourrierRecu() { return 31; }
        public static int getEtatOpRepayer() { return -1; }
        public static int getEtatPrivilegerRetourRelance() { return 2; }
        public static int getEtatEvalue() { return 9; }
        public static int getEtatGrandLivreDejaRepporte() { return 15; }
        public static int getEtatJournalFermer() { return 15; }
        public static int getEtatCmViseParDg() { return 9; }
        public static int getEtatCmViseParDc() { return 11; }
        public static int getEtatCmEnregistre() { return 15; }
        public static int getEtatReleveConstater() { return 20; }
        public static int getEtatImmoRemiseMagasin() { return 16; }
        public static int getEtatDemandeLivre() { return 9; }
        public static int getEtatDemandeAccepte() { return 11; }
        public static int getEtatDemandeLivraisonPrepare() { return 3; }
        public static int getEtatDemandeLivraisonEnvoye() { return 5; }
        public static int getEtatDemandeLivraisonRecue() { return 11; }
        public static int getEtatDemandeEnvoye() { return 3; }
        public static int getEtatDemandeRecue() { return 5; }
        public static int getEtatDemandeVise() { return 7; }
        public static int getEtatTefInclusTitreValider() { return 41; }
        public static int getEtatTefInclusTitreRejeter() { return 40; }
        public static int getEtatOpInclusTitreRejeter() { return 30; }
        public static int getEtatOpInclusTitreValider() { return 31; }
        public static int getEtatOpInclusTitreCreer() { return 32; }
        public static int getEtatOvInclusTitreValider() { return 21; }
        public static int getEtatOvInclusTitreRejeter() { return 20; }
        public static int getEtatOvInclusTitreCree() { return 12; }
        public static int getEtatPensSusp() { return 8; }
        public static int getEtatImmoCondamne() { return 20; }
        public static int getEtatImmoCede() { return 30; }
        public static int getEtatMedicamentLivre() { return 2; }
        public static int getEtatMedicamentNonLivre() { return 1; }
        public static int getEtatDossierAnnuler() { return -1; }
        public static int getEtatEcritureContre() { return 100; }
        public static int getEtatDossierRecue() { return 2; }
        public static int getEtatPaye() { return 51; }
        public static int getEtatTalonDNOk() { return 41; }
        public static int getEtatEcritureCessionGenerer() { return 16; }
        public static int getEtatDemandePriseEnChargeDejaPrise() { return 17; }
        public static int getEtatDemandeConsultationDejaConsulte() { return 17; }
        public static int getEtatImmoAttribuer() { return 17; }
        public static int getEtatDnok() { return 21; }

        public static string getSignificationSituationDroit(int situation)
        {
            if (situation == 28 || situation == 38 || situation == 48)
            {
                return "Suspension automatique";
            }
            if (situation == 11)
            {
                return "Situation ok";
            }
            if (situation == 8)
            {
                return "Suspendue";
            }
            if (situation == 9)
            {
                return "Bloquée";
            }
            if (situation == 18)
            {
                return "Rappel";
            }
            return "";
        }

        public static int getEtatEcritureGenerer() { return 15; }
        public static int getEtatCreer() { return 1; }
        public static int getEtatRejeter() { return 10; }
        public static int getEtatObjetRejeter() { return 10; }
        public static int getEtatEcritureValider() { return 11; }
        public static int getEtatSituationdroitOK() { return 11; }
        public static int getEtatSituationdroitSuspendue() { return 8; }
        public static int getEtatSituationdroitBloquer() { return 9; }
        public static int getEtatSituationdroitRappel() { return 18; }
        public static int getEtatTefEnCasOvCloturer() { return 19; }
        public static int getEtatTefEnCasOvValider() { return 31; }
        public static int getEtatTefRejeter() { return 10; }
        public static int getEtatObjetValider() { return 11; }
        public static int getEtatTefEnCasOvRejeter() { return 30; }
        public static int getEtatAnnuler() { return 0; }
        public static int getEtatTefEnCasOpValider() { return 21; }
        public static int getEtatValiderSupOp() { return 11; }
        public static int getEtatCloture() { return 9; }
        public static int getEtatTefCloture() { return 9; }
        public static int getEtatTefEnCasOpRejeter() { return 20; }
        public static int getEtatOpInclusOvCree() { return 12; }
        public static int getEtatOpInclusOvCloture() { return 19; }
        public static int getEtatOvCloture() { return 9; }
        public static int getEtatOpInclusOvRejeter() { return 20; }
        public static int getEtatRejetSupOv() { return 10; }
        public static int getEtatOpInclusOvValide() { return 21; }
        public static int getEtatValiderSupOv() { return 11; }
        public static int getEtatValiderSupTef() { return 11; }
        public static int getEtatRejetSupOp() { return 10; }
        public static int getEtatValider() { return 11; }
        public static int getEtatSituationdroitSuspensionAutoPMD() { return 28; }
        public static int getEtatFinPlacement() { return 22; }
        public static int getEtatTefFictif() { return 61; }

        public static string etatToChaine(string valeur)
        {
            int val = Utilitaire.stringToInt(valeur);
            if (val == getEtatAnnuler())
            {
                return "<b style='color:orange'>ANNUL&Eacute;(E)</b>";
            }
            if (val == getEtatCloture())
            {
                return "<b style='color:blue'>CLOTUR&Eacute;(E)</b>";
            }
            if (val == getEtatDebauche())
            {
                return "<b style='color:grey'>DEBAUCH&Eacute;(E)</b>";
            }
            if (val == getEtatEditionCloturee())
            {
                return "<b style='color:blue'>CL&Ocirc;TUR&Eacute;E</b>";
            }
            if (val == getEtatEditionRecalculee())
            {
                return "<b style='color:grey'>RECALCUL&Eacute;E</b>";
            }
            if (val >= getEtatValider())
            {
                return "<b style='color:green'>VIS&Eacute;(E)</b>";
            }
            if (val >= getEtatEnAttente())
            {
                return "<b style='color:red'>VIS&Eacute;(E)</b>";
            }
            if (val >= getEtatPaye())
            {
                return "<b style='color:red'>PAY&Eacute;(E)</b>";
            }
            if (val == getEtatRejeter())
            {
                return "<b style='color:red'>REJET&Eacute;(E)</b>";
            }
            if (val == getEtatCreer())
            {
                return "<b style='color:lightskyblue'>CR&Eacute;&Eacute;(E)</b>";
            }
            if (val == getEtatEcritureGenerer())
            {
                return "<b>ECRITURE ACQUISITION GENER&Eacute;(E)</b>";
            }
            if (val == getEtatEcritureCessionGenerer())
            {
                return "<b>ECRITURE CESSION GENER&Eacute;(E)</b>";
            }
            if (val == getEtatDemandeConsultationDejaConsulte())
            {
                return "<b>CONSULTATION GENER&Eacute;E POUR CETTE DEMANDE</b>";
            }
            if (val == getEtatMedicamentLivre())
            {
                return "<b>Livr&eacute;</b>";
            }
            if (val == getEtatMedicamentNonLivre())
            {
                return "<b>Non Livr&eacute;</b>";
            }
            if (val == getEtatFinPlacement())
            {
                return "<b>Cl&ocirc;tur&eacute;</b>";
            }
            if (val == getEtatRappelGenerer())
            {
                return "<b style='color:blue'>RAPPEL GENER&Eacute;</b>";
            }
            if (val == getEtatretourner())
            {
                return "<b style='color:blue'>Retourné/Rendu</b>";
            }
            if (val == getEtatTalonDNOk())
            {
                return "<b style='color:blue'>TALON DN OK</b>";
            }
            return "<b>AUTRE</b>";
        }

        public static int getEtatSituationdroitSuspensionAutoBAF() { return 38; }
        public static int getEtatSituationdroitSuspensionAutoCIE() { return 48; }
        public static int getEtatEnAttente() { return 7; }
        public static int getEtatProforma() { return 8; }
        public static int getEtatVehiculeDisponible() { return 0; }
        public static int getEtatVehiculeMaintenance() { return 1; }
        public static int getEtatVehiculeEnDeplacement() { return 2; }
        public static int getEtatTalonVentillationValider() { return 21; }
        public static int getConstanteEtatFinaliser() { return 4; }
        public static int getEtatBCTefCreer() { return 17; }
        public static int getEtatPlanningEntretienNonRealise() { return 0; }
        public static int getEtatPlanningEntretienRealise() { return 1; }
        public static int getEtatretourner() { return 16; }
        public static int getEtatRadie() { return 2; }
        public static int getEtatDossierRetourne() { return 8; }
        public static int getEtatArchiveDetruiser() { return 0; }
        public static int getEtatdispatcher() { return 12; }
        public static int getEtatNonRecue() { return -1; }
        public static int getEtatLivreDisponible() { return 11; }
        public static int getEtatLivreIndisponible() { return 12; }
        public static int getEtatSupprimer() { return -11; }
        public static int getEtatPretRetour() { return etatPretretour; }
        public static int getEtatRDeclarationConstater() { return 20; }
        public static int getEtatMissionTermine() { return 21; }
        public static int getEtatCourrierEntrant() { return 21; }
        public static int getEtatCourrierSortant() { return 20; }
        public static int getEtatORPaye() { return 20; }
        public static int getEtatNotificationLue() { return 2; }
        public static int getEtatNotificationNonLue() { return 1; }
        public static int getEtatRappelGenerer() { return 44; }
        public static int getEtatEditionRecalculee() { return 15; }
        public static int getEtatValideNonApprouve() { return 5; }
        public static int getPayerAvance() { return 30; }
        public static int getEnCours() { return 3; }
        public static int getIngdisponible() { return 11; }
        public static int getIngindisponible() { return 1; }
        public static int getUpdateEtat() { return -1; }
        public static int getEtatVoarayCuisinier() { return 10; }
        public static int getEtatRembourser() { return 5; }
        public static int getEtatAnnulerPayer() { return 6; }
        public static int getEtatACloturer() { return 8; }
        public static int getEtatALivrer() { return 12; }
        public static string getEtatreport() { return "5"; }
        public static int getEffectuer() { return 12; }
        public static int getCloture() { return 9; }
        public static int getFait() { return 10; }
        public static int getValider() { return 11; }
        public static int getPayer() { return 40; }
        public static int getLivrer() { return 20; }
        public static int getEtatFait() { return 10; }
        public static int getEtatLivraison() { return 20; }
        public static int getEtatEncoursPayement() { return 30; }

        public static string etatToChaineLivraison(int valeur)
        {
            return etatToChaineLivraison(JString.valueOf(valeur));
        }

        public static string etatToChaineLivraison(string valeur)
        {
            int val = Utilitaire.stringToInt(valeur);
            if (val == getEtatCreer()) return "Cr&eacute;e";
            if (val == getEtatValider()) return "Valid&eacute;";
            if (val == getEtatAnnuler()) return "Annul&eacute;";
            if (val == getEtatCloture()) return "Cl&ocirc;tur&eacute;";
            if (val == getEtatLivraison() || val == getEtatPaye()) return "Livr&eacute;e";
            if (val == getEtatFait()) return "Fait";
            if (val == getEtatRembourser()) return "Rembours&eacute;";
            if (val == getEtatACloturer()) return "A Cloturer";
            if (val == getEtatALivrer()) return "A Livrer";
            if (val == getEtatEncoursPayement()) return "<b style='color:yellow'>EN COURS DE PAIEMENT</b>";
            if (val == getPayerAvance()) return "Avance Pay&eacute;e";
            return "AUTRE";
        }

        public static int chaineToEtat(string chaine)
        {
            if (chaine.compareToIgnoreCase("cree") == 0) return getEtatCreer();
            if (chaine.compareToIgnoreCase("valide") == 0 || chaine.compareToIgnoreCase("cloture") == 0) return getEtatValider();
            int val = Utilitaire.stringToInt(chaine);
            if (val > 0) return val;
            return 0;
        }
    }
}
