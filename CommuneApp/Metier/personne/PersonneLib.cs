namespace personne
{
    // Consultation d'une personne (vue PERSONNE_LIB) : logement, fokontany et commune de residence
    public class PersonneLib : Personne
    {
        private string adresse_logement;
        private string id_fokontany;
        private string nom_fokontany;
        private string id_commune;
        private string nom_commune;
        private string nom_complet;   // "NOM Prenom (PRS...)" pour les listes deroulantes
        private string statut;        // Resident, Decede, Parti (hors registre), Sans logement

        private string vie;   // Vivant / Decede

        public virtual string getVie() { return vie; }
        public virtual void setVie(string vie) { this.vie = vie; }

        private string situation_matrimoniale;   // Celibataire, Marie(e), Divorce(e), Veuf / Veuve (deduite des actes)

        public virtual string getSituation_matrimoniale() { return situation_matrimoniale; }
        public virtual void setSituation_matrimoniale(string situation_matrimoniale) { this.situation_matrimoniale = situation_matrimoniale; }

        public virtual string getStatut() { return statut; }
        public virtual void setStatut(string statut) { this.statut = statut; }

        public virtual string getNom_complet() { return nom_complet; }
        public virtual void setNom_complet(string nom_complet) { this.nom_complet = nom_complet; }

        public PersonneLib() {
            this.setNomTable("PERSONNE_LIB");
        }

        public virtual string getAdresse_logement() { return adresse_logement; }
        public virtual void setAdresse_logement(string adresse_logement) { this.adresse_logement = adresse_logement; }

        public virtual string getId_fokontany() { return id_fokontany; }
        public virtual void setId_fokontany(string id_fokontany) { this.id_fokontany = id_fokontany; }

        public virtual string getNom_fokontany() { return nom_fokontany; }
        public virtual void setNom_fokontany(string nom_fokontany) { this.nom_fokontany = nom_fokontany; }

        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }
    }
}
