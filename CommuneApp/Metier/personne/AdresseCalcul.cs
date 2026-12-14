namespace personne
{
    // Adresses deduites des mouvements (vue ADRESSE_CALCUL), lecture seule : source de Adresse.reconstruire.
    public class AdresseCalcul : Adresse
    {
        public AdresseCalcul() {
            this.setNomTable("ADRESSE_CALCUL");
        }
    }
}
