namespace stock
{
    // STOCK_BON.TYPE_BON : origine et sens d'un bon de stock.
    public static class TypeBon
    {
        public const string LIVRAISON = "LIVRAISON";                     // sortie : articles vendus (vente.Livraison)
        public const string RECEPTION = "RECEPTION";                     // entree : articles achetes (achat.Reception, facture directe)
        public const string RETOUR_CLIENT = "RETOUR_CLIENT";             // entree : avoir d'un client
        public const string RETOUR_FOURNISSEUR = "RETOUR_FOURNISSEUR";   // sortie : avoir d'un fournisseur
        public const string ENTREE_DIVERSE = "ENTREE_DIVERSE";           // don, stock de depart (stock.Ajustement)
        public const string SORTIE_DIVERSE = "SORTIE_DIVERSE";           // consommation d'un service, perte (stock.Ajustement)
        public const string INVENTAIRE = "INVENTAIRE";                   // quantite comptee : l'ecart corrige le stock (stock.Ajustement)

        public static bool estEntree(string type) {
            return RECEPTION.Equals(type) || RETOUR_CLIENT.Equals(type) || ENTREE_DIVERSE.Equals(type);
        }

        // debut du numero : BL-2026-0001, BR-2026-0001...
        public static string prefixe(string type) {
            switch (type) {
                case LIVRAISON: return "BL";
                case RECEPTION: return "BR";
                case RETOUR_CLIENT: return "RC";
                case RETOUR_FOURNISSEUR: return "RF";
                default: return "MS";
            }
        }

        public static string libelle(string type) {
            switch (type) {
                case LIVRAISON: return "Bon de livraison";
                case RECEPTION: return "Bon de réception";
                case RETOUR_CLIENT: return "Retour du client";
                case RETOUR_FOURNISSEUR: return "Retour au fournisseur";
                case ENTREE_DIVERSE: return "Entrée de stock";
                case SORTIE_DIVERSE: return "Sortie de stock";
                default: return "Inventaire";
            }
        }
    }
}
