using System.Text;
using JavaCompat;

namespace affichage
{
    public class Dashboard : Page
    {
        private DashCard[] cards;
        private string htmlCards;
        private string htmlCorps;
        private string apres;
        private int colSpanCards = -1;
        private bool sansRecap;

        public virtual bool isSansRecap()
        {
            return this.sansRecap;
        }

        public virtual void setSansRecap(bool sansRecap)
        {
            this.sansRecap = sansRecap;
        }

        public virtual int getColSpanCards()
        {
            return this.colSpanCards;
        }

        public virtual void setColSpanCards(int colSpanCards)
        {
            this.colSpanCards = colSpanCards;
        }

        public virtual string getApres()
        {
            return this.apres;
        }

        public virtual void setApres(string apres)
        {
            this.apres = apres;
        }

        public virtual string getHtmlCorps()
        {
            return this.htmlCorps;
        }

        public virtual void setHtmlCorps(string htmlCorps)
        {
            this.htmlCorps = htmlCorps;
        }

        public virtual string getHtmlCards()
        {
            return this.htmlCards;
        }

        public virtual void setHtmlCards(string htmlCards)
        {
            this.htmlCards = htmlCards;
        }

        public virtual DashCard[] getCards()
        {
            return this.cards;
        }

        public virtual void setCards(DashCard[] cards)
        {
            this.cards = cards;
        }

        public virtual void creerObjetDashCards()
        {
            foreach (DashCard card in getCards())
            {
                card.setUtilisateur(getUtilisateur());
                card.setLien(getLien());
                card.setApres(getApres());
                card.creerObjetDashCard();
                card.setLienPage(card.getLienPage() + card.getFormu().getListeCritereString());
                if (getColSpanCards() != -1)
                {
                    card.setColSpan(getColSpanCards());
                }
                if (isSansRecap())
                {
                    card.setSansRecap(true);
                }
            }
        }

        public virtual void creerObjetPage()
        {
            creerObjetDashCards();
            makeHtmlCards();
            setHtmlCorps("");
            makeHtml();
        }

        public Dashboard(DashCard[] cards)
        {
            this.cards = cards;
            Formulaire formu = null;
            foreach (DashCard card in cards)
            {
                if (formu == null && card.isAvecDate())
                {
                    formu = card.getFormu();
                }
                else if (formu != null && card.isAvecDate())
                {
                    card.setFormu(formu);
                }
            }
            setFormu(formu);
        }

        public virtual void makeHtmlCards()
        {
            StringBuilder html = new StringBuilder();
            foreach (DashCard card in getCards())
            {
                html.append(card.getHtml());
            }
            setHtmlCards(html.toString());
        }

        public override void makeHtml()
        {
            string html = JString.valueOf(getHtmlCards()) + JString.valueOf(getHtmlCorps());
            setHtml(html);
        }

        public virtual string getHtmlFormu()
        {
            string html = getFormu().getHtmlEnsemble();
            return cacherMotsCles(html);
        }

        private string cacherMotsCles(string html)
        {
            return html.replaceFirst("(<div[^>]*class=\"mots-cless\"[^>]*)", "$1 style=\"display:none\"");
        }
    }
}
