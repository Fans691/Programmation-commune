namespace personne
{
    // Periodes deduites des mouvements (vue HABITATION_CALCUL), lecture seule : source de Habitation.reconstruire.
    public class HabitationCalcul : Habitation
    {
        public HabitationCalcul() {
            this.setNomTable("HABITATION_CALCUL");
        }
    }
}
