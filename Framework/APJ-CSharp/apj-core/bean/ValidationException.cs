using System;
using System.Collections.Generic;

namespace bean
{
    public class ValidationException : Exception
    {
        private string messageavalider;
        private bool response = false;
        private ClassMAPTable objet;
        private string acte;
        private List<ClassMAPTable> liste_object;

        public virtual ClassMAPTable getObjet()
        {
            return this.objet;
        }

        public virtual void setObjet(ClassMAPTable objet)
        {
            this.objet = objet;
        }

        public virtual string getActe()
        {
            return this.acte;
        }

        public virtual void setActe(string acte)
        {
            this.acte = acte;
        }

        public virtual bool isResponse()
        {
            return this.response;
        }

        public virtual void setResponse(bool response)
        {
            this.response = response;
        }

        public virtual string getMessageavalider()
        {
            return this.messageavalider;
        }

        public virtual void setMessageavalider(string messageavalider)
        {
            this.messageavalider = messageavalider;
        }

        public ValidationException(string messageavalider)
        {
            setMessageavalider(messageavalider);
        }

        public ValidationException(string messageavalider, ClassMAPTable objet, string acte)
        {
            this.messageavalider = messageavalider;
            this.objet = objet;
            this.acte = acte;
        }

        public ValidationException(string messageavalider, string acte)
        {
            this.messageavalider = messageavalider;
            this.acte = acte;
        }

        public ValidationException(string message, bool response)
        {
            setMessageavalider(this.messageavalider);
            setResponse(response);
        }

        public virtual List<ClassMAPTable> getListe_object()
        {
            return this.liste_object;
        }

        public virtual void setListe_object(List<ClassMAPTable> liste_object)
        {
            this.liste_object = liste_object;
        }
    }
}
