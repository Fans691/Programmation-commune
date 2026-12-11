using System;
using System.Text;
using constante;
using JavaCompat;
using user;
using utilitaire;

namespace affichage
{
    public class DashboardApjOpt : Page
    {
        private DashboardGraph[] graphs;
        private string apres;
        private Page[] dataPages;

        public DashboardApjOpt(DashboardGraph[] graphs, UserEJB u)
        {
            setUtilisateur(u);
            setGraphs(graphs);
        }

        public virtual void creerObjetPage()
        {
            creerObjetPage(true);
        }

        public virtual void creerObjetPage(bool autoGraph)
        {
            Connection con = null;
            try
            {
                con = (new UtilDB()).GetConn();
                foreach (DashboardGraph graph in getGraphs())
                {
                    if (graph != null)
                    {
                        if (graph.getPageRecherche() != null) graph.getPageRecherche().setIsGraphe(true);
                        if (graph.getPageRechercheGroupe() != null) graph.getPageRechercheGroupe().setIsGraphe(true);
                        if (autoGraph && graph.getEtat() < ConstanteDashboard.ETAT_PAGE_CREE)
                        {
                            graph.creerObjetPage(con);
                        }
                        graph.setLien(getLien());
                        graph.creerObjetGraph();
                        graph.setLienPage(graph.getLienPage() + graph.getFormu().getListeCritereString());
                        graph.makeHtml();
                    }
                }
                DashboardGraphType[] ordre = { DashboardGraphType.CARD, DashboardGraphType.PIE, DashboardGraphType.DOUGHNUT, DashboardGraphType.BAR, DashboardGraphType.LINE, DashboardGraphType.UNDEFINED };
                StringBuilder html = new StringBuilder();
                foreach (DashboardGraphType type in ordre)
                {
                    StringBuilder rowContent = new StringBuilder();
                    foreach (DashboardGraph graph in getGraphs())
                    {
                        if (graph != null && graph.getType() == type)
                        {
                            rowContent.append(graph.getHtml());
                        }
                    }
                    if (rowContent.length() > 0)
                    {
                        html.append("<div class=\"row dashboard-row dashboard-row-").append(type.getVal()).append("\">").append(rowContent).append("</div>");
                    }
                }
                setHtml(html.toString());
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (con != null)
                {
                    con.close();
                }
            }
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

        public virtual DashboardGraph[] getGraphs()
        {
            return this.graphs;
        }

        public virtual void setGraphs(DashboardGraph[] graphs)
        {
            Formulaire formu = null;
            foreach (DashboardGraph graph in graphs)
            {
                if (graph != null)
                {
                    if (formu == null && graph.isAvecDate())
                    {
                        formu = graph.getFormu();
                    }
                    else if (formu != null && graph.isAvecDate())
                    {
                        graph.setFormu(formu);
                    }
                    graph.setUtilisateur(getUtilisateur());
                }
            }
            setFormu(formu);
            this.graphs = graphs;
        }

        public virtual string getApres()
        {
            return this.apres;
        }

        public virtual void setApres(string apres)
        {
            this.apres = apres;
        }

        public virtual void setDataPages(Page[] dataPages)
        {
            this.dataPages = dataPages;
        }

        public virtual Page[] getDataPages()
        {
            return this.dataPages;
        }
    }
}
