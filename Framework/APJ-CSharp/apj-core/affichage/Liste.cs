using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using bean;
using JavaCompat;
using utilitaire;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class Liste : Champ
    {
        private string colAffiche;
        private string colValeur;
        private ClassMAPTable singleton;
        private object[] valeurBrute;
        private string[] colValeurBrute;
        private string apresW = "";

        public Liste() { }

        public Liste(string nom) : base(nom)
        {
        }

        public Liste(ClassMAPTable[] f)
        {
            setBase(f);
        }

        public Liste(string nom, object[] f, string defaut) : base(nom)
        {
            setValeurBrute(f);
            setDefaultSelected(defaut);
        }

        public Liste(string nom, ClassMAPTable f) : base(nom)
        {
            setSingleton(f);
        }

        public Liste(string nom, object[] f) : base(nom)
        {
            setValeurBrute(f);
        }

        public Liste(string nom, string lib, object[] f) : base(nom)
        {
            setLibelle(lib);
            setValeurBrute(f);
        }

        public Liste(string nom, ClassMAPTable f, string colAff) : base(nom)
        {
            setSingleton(f);
            setColAffiche(colAff);
        }

        public Liste(string nom, ClassMAPTable f, string colAff, string colV) : base(nom)
        {
            setSingleton(f);
            setColAffiche(colAff);
            setColValeur(colV);
        }

        public Liste(string nom, ClassMAPTable f, string colAff, string colV, string awhere) : base(nom)
        {
            setSingleton(f);
            setColAffiche(colAff);
            setColValeur(colV);
            setApresW(awhere);
        }

        public Liste(string nom, object[] f, string[] valeur) : base(nom)
        {
            setValeurBrute(f);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeMois()
        {
            string[] affiche = { "Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Aout", "Septembre", "Octobre", "Novembre", "Décembre" };
            string[] valeur = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeAnnee()
        {
            int anneeReference;
            string anneeChoisie = getValeur();
            if (anneeChoisie == null || anneeChoisie.compareToIgnoreCase("") == 0)
            {
                anneeChoisie = getDefaultSelected();
            }
            if (anneeChoisie != null && anneeChoisie.compareToIgnoreCase("") != 0)
            {
                try
                {
                    anneeReference = Utilitaire.stringToInt(anneeChoisie);
                }
                catch (Exception)
                {
                    anneeReference = Utilitaire.getAneeEnCours();
                }
            }
            else
            {
                anneeReference = Utilitaire.getAneeEnCours();
            }
            int anneeDebut = anneeReference - 10;
            int anneeFin = anneeReference + 1;
            int nombreAnnees = anneeFin - anneeDebut + 1;
            string[] affiche = new string[nombreAnnees];
            string[] valeur = new string[nombreAnnees];
            for (int i = 0; i < nombreAnnees; i++)
            {
                int annee = anneeDebut + i;
                affiche[i] = JString.valueOf(annee);
                valeur[i] = JString.valueOf(annee);
            }
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
            if (getDefaultSelected() == null || getDefaultSelected().compareToIgnoreCase("") == 0)
            {
                setDefaultSelected(JString.valueOf(anneeReference));
            }
        }

        public virtual void makeListeOuiNon()
        {
            string[] affiche = { "NON", "OUI" };
            string[] valeur = { "0", "1" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeOuiNon2()
        {
            string[] affiche = { "NON", "OUI", "AVOIR" };
            string[] valeur = { "0", "1", "2" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeChamp()
        {
            string[] affiche = { "SOLDE", "CUMUL" };
            string[] valeur = { "SOLDE", "CUMUL" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeDbCr()
        {
            string[] affiche = { "DB", "CR" };
            string[] valeur = { "DB", "CR" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public Liste(string nom, ClassMAPTable[] f, string colAff, string colV) : base(nom)
        {
            setBase(f);
            setColAffiche(colAff);
            setColValeur(colV);
        }

        public Liste(string nom, ClassMAPTable f, string colAff, string colV, Connection c) : base(nom)
        {
            setSingleton(f);
            setColAffiche(colAff);
            setColValeur(colV);
            findData(c);
        }

        public Liste(string nom, ClassMAPTable f, string colAff, string colV, bool multiple) : base(nom)
        {
            setSingleton(f);
            setColAffiche(colAff);
            setColValeur(colV);
            setEstMultiple(multiple);
        }

        public override void findData(Connection c)
        {
            if (getSingleton() != null)
            {
                string aW = " order by " + getColAffiche() + " ASC";
                ClassMAPTable[] ret = (ClassMAPTable[])CGenUtil.rechercher(getSingleton(), null, null, c, getApresW() + aW);
                setBase(ret);
            }
        }

        public virtual string makeHtmlValeur(string temp)
        {
            for (int i = 0; i < (getValeurBrute()).Length; i++)
            {
                string champValeur = "";
                if (getColValeurBrute() == null)
                {
                    champValeur = JString.toStr(this.valeurBrute[i]);
                }
                else
                {
                    champValeur = getColValeurBrute()[i];
                }
                string champAffiche = JString.toStr(getValeurBrute()[i]);
                if (getValeurBrute()[i] is BeanChamp)
                {
                    FieldInfo f = ((BeanChamp)getValeurBrute()[i]).getNomClasse();
                    if (f != null)
                    {
                        LibelleAffichage la = f.getAnnotation<LibelleAffichage>();
                        if (la != null && la.value() != null && !la.value().isEmpty())
                        {
                            champAffiche = la.value();
                        }
                    }
                }
                string selected = "";
                if (champValeur.compareToIgnoreCase(getValeur()) == 0)
                {
                    selected = "selected";
                }
                else if ((getValeur() == null || getValeur().compareToIgnoreCase("") == 0) && getDefaultSelected() != null && getDefaultSelected().compareToIgnoreCase("") != 0 &&
                    champValeur.compareToIgnoreCase(getDefaultSelected()) == 0)
                {
                    selected = "selected";
                }
                temp = temp + "<option value='" + champValeur + "' " + selected + ">" + champAffiche + "</option>";
            }
            return temp;
        }

        public override void makeHtml()
        {
            string temp = "";
            if (getEstRadio())
            {
                bool tousChecked; temp = temp + "<style>\n  .radio-chip-group {\n    display: flex;\n    flex-wrap: wrap;\n    gap: 8px;\n  }\n  .radio-chip-item {\n    position: relative;\n    display: inline-flex;\n    cursor: pointer;\n  }\n  .radio-chip-item .hidden-radio {\n    position: absolute;\n    opacity: 0;\n    width: 0;\n    height: 0;\n    margin: 0;\n  }\n  .radio-chip-item .chip-content {\n    display: flex;\n    align-items: center;\n    gap: 8px;\n    height: 36px;\n    box-sizing: border-box;\n    padding: var(--Bases-4-space-2, 8px) var(--Bases-4-space-3, 12px);\n    border: 1px solid var(--Border, #f3f4f4);\n    border-radius: var(--radius-r2, 8px);\n    background: #ffffff;\n    transition: border-color 0.15s ease, padding 0.15s ease;\n    user-select: none;\n  }\n  .radio-chip-item .chip-text {\n    font-family: 'DM Sans', sans-serif;\n    font-weight: 400;\n    font-size: 14px;\n    line-height: normal;\n    color: var(--Text-text-primary, #1c1f21);\n    white-space: nowrap;\n  }\n  .radio-chip-item .chip-check {\n    display: none;\n    align-items: center;\n    justify-content: center;\n    width: 16px;\n    height: 16px;\n    font-size: 16px;\n    color: var(--Primaire-blue-main-color, #2b68d9);\n    flex-shrink: 0;\n  }\n  /* S\u00E9lectionn\u00E9 : bordure bleue 2px + ic\u00F4ne check.\n     On retire 1px de padding pour compenser le +1px de bordure\n     et garder la m\u00EAme taille de chip (pas de \"saut\" visuel). */\n  .radio-chip-item .hidden-radio:checked ~ .chip-content {\n    border: 2px solid var(--Primaire-blue-main-color, #2b68d9);\n    padding: calc(var(--Bases-4-space-2, 8px) - 1px) calc(var(--Bases-4-space-3, 12px) - 1px);\n  }\n  .radio-chip-item .hidden-radio:checked ~ .chip-content .chip-check {\n    display: flex;\n  }\n  .radio-chip-item .hidden-radio:focus-visible ~ .chip-content {\n    outline: 2px solid var(--Primaire-blue-main-color, #2b68d9);\n    outline-offset: 2px;\n  }\n</style>\n";
                List<string> selected = parseSelectedValues(getValeur());
                bool hasSelection = !selected.isEmpty();
                temp = temp + "<div class='radio-chip-group' id='" + getNom() + "_radio'>\n";
                if (hasSelection)
                {
                    tousChecked = selected.contains(constante.ConstanteAffichage.asterisque);
                }
                else
                {
                    tousChecked = (getDefaultSelected() == null || constante.ConstanteAffichage.asterisque.equalsIgnoreCase(getDefaultSelected()));
                }
                temp = temp + buildRadioChip(getNom(), constante.ConstanteAffichage.asterisque, "Tous", tousChecked);
                if (getBase() != null && (getBase()).Length > 0)
                {
                    for (int i = 0; i < (getBase()).Length; i++)
                    {
                        bool @checked; string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                        string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                        if (hasSelection)
                        {
                            @checked = selected.contains(champValeur);
                        }
                        else
                        {
                            @checked = (getDefaultSelected() != null && champValeur.equalsIgnoreCase(getDefaultSelected()));
                        }
                        temp = temp + buildRadioChip(getNom(), champValeur, champAffiche, @checked);
                    }
                }
                else if (getValeurBrute() != null && (getValeurBrute()).Length > 0)
                {
                    for (int i = 0; i < (getValeurBrute()).Length; i++)
                    {
                        bool @checked; string champAffiche = JString.valueOf(getValeurBrute()[i]);
                        string champValeur = (getColValeurBrute() != null && i < (getColValeurBrute()).Length) ? getColValeurBrute()[i] : champAffiche;
                        if (hasSelection)
                        {
                            @checked = selected.contains(champValeur);
                        }
                        else
                        {
                            @checked = (getDefaultSelected() != null && champValeur.equalsIgnoreCase(getDefaultSelected()));
                        }
                        temp = temp + buildRadioChip(getNom(), champValeur, champAffiche, @checked);
                    }
                }
                temp = temp + "</div>\n";
                setHtml(temp);
                return;
            }
            if (getEstMultiple())
            {
                temp = temp + "<style>\n\n.filtre-nb.badge-count {\n  text-align: center;\n}\n  .dropdown.multiselect-checkbox {\n    margin: 0;\n    position: relative;\n    width: 100%;\n  }\n  .btn.btn-secondary.btn-small.dropdown-toggle {\n    padding: var(--Bases-4-space-2, 8px) var(--Bases-4-space-3, 12px);\n    height: 34px;\n    width: 100%;\n    display: flex;\n    align-items: center;\n    justify-content: space-between;\n  }\n  .dropdown-toggle .arrow-icon {\n    transition: transform 0.3s ease;\n  }\n  .multiselect-checkbox.open .dropdown-toggle .arrow-icon {\n    transform: rotate(180deg);\n  }\n  /* Menu flottant avec position FIXED pour sortir de la modale */\n  .custom-dropdown-menu {\n    display: none;\n    position: fixed; /* <-- LE SECRET EST L\u00C0 */\n    background: #ffffff;\n    border: 1px solid var(--Border, #E5E7EB);\n    border-radius: 12px;\n    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.15);\n    z-index: 999999; /* Toujours au premier plan */\n    overflow: hidden;\n  }\n  .custom-dropdown-menu.show {\n    display: block;\n    animation: fadeInMenu 0.15s ease-out;\n  }\n  @keyframes fadeInMenu {\n    from { opacity: 0; transform: translateY(-5px); }\n    to { opacity: 1; transform: translateY(0); }\n  }\n  .checkbox-list-wrapper {\n    max-height: 220px;\n    overflow-y: auto;\n    display: flex;\n    flex-direction: column;\n    gap: 12px;\n    padding: 16px;\n  }\n  .custom-dropdown-item {\n    display: flex;\n    align-items: center;\n    gap: 12px;\n    cursor: pointer;\n    margin: 0;\n  }\n  .hidden-cb {\n    position: absolute;\n    opacity: 0;\n    cursor: pointer;\n    height: 0;\n    width: 0;\n  }\n  .custom-cb {\n    width: 22px;\n    height: 22px;\n    border-radius: 6px;\n    border: 1.5px solid var(--Onyx-200, #9b9ea0);\n    display: flex;\n    align-items: center;\n    justify-content: center;\n    transition: all 0.2s ease;\n    background: white;\n    flex-shrink: 0;\n  }\n  .cb-text {\n    font-size: 14px;\n    color: var(--Onyx-700, #1c1f21);\n    font-weight: 500;\n    user-select: none;\n  }\n  .custom-cb .check-icon {\n    font-size: 16px;\n    color: white;\n    opacity: 0;\n    transform: scale(0.5);\n    transition: all 0.2s cubic-bezier(0.4, 0, 0.2, 1);\n  }\n  .hidden-cb:checked ~ .custom-cb {\n    background-color: var(--Primaire-blue-main-color, #2b68d9);\n    border-color: var(--Primaire-blue-main-color, #2b68d9);\n  }\n  .hidden-cb:checked ~ .custom-cb .check-icon {\n    opacity: 1;\n    transform: scale(1);\n  }\n  .checkbox-list-wrapper::-webkit-scrollbar { width: 6px; }\n  .checkbox-list-wrapper::-webkit-scrollbar-thumb { background-color: var(--Onyx-100, #c3c5c6); border-radius: 4px; }\n</style>\n";
                string idBloc = getNom() + "_ms";
                List<string> selected = parseSelectedValues(getValeur());
                temp = temp + "<div class='dropdown multiselect-checkbox' id='" + idBloc + "'>\n";
                temp = temp + "  <button type='button' class='btn btn-secondary btn-small dropdown-toggle' aria-expanded='false'>\n";
                temp = temp + "    <span class='dropdown-label'>Choisir</span><i class='material-symbols-rounded arrow-icon'>expand_more</i>\n";
                temp = temp + "  </button>\n";
                temp = temp + "  <div class='custom-dropdown-menu'>\n";
                temp = temp + "    <div class='checkbox-list-wrapper'>\n";
                temp = temp + "      <label class='custom-dropdown-item'>\n";
                temp = temp + "        <input type='checkbox' name='" + getNom() + "' value='%' class='hidden-cb' " + (selected.contains("%") ? "checked" : "") + ">\n";
                temp = temp + "        <span class='custom-cb'><i class='material-symbols-rounded check-icon'>check</i></span>\n";
                temp = temp + "        <span class='cb-text'>Tous</span>\n";
                temp = temp + "      </label>\n";
                if (getBase() != null && (getBase()).Length > 0)
                {
                    for (int i = 0; i < (getBase()).Length; i++)
                    {
                        string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                        string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                        bool @checked = selected.contains(champValeur);
                        temp = temp + "      <label class='custom-dropdown-item'>\n";
                        temp = temp + "        <input type='checkbox' name='" + getNom() + "' value='" + escapeHtml(champValeur) + "' class='hidden-cb' " + (@checked ? "checked" : "") + ">\n";
                        temp = temp + "        <span class='custom-cb'><i class='material-symbols-rounded check-icon'>check</i></span>\n";
                        temp = temp + "        <span class='cb-text'>" + escapeHtml(champAffiche) + "</span>\n";
                        temp = temp + "      </label>\n";
                    }
                }
                temp = temp + "    </div>\n";
                temp = temp + "    <div class='dropdown-action-row' style='display:flex;align-items:center;justify-content:space-between;padding:12px 16px;border-top:1px solid var(--Onyx-050, #ebebec);'>\n";
                temp = temp + "      <span class='reset-link clear-multi' style='color:var(--Primaire-blue-main-color, #2b68d9);font-size:14px;font-weight:600;cursor:pointer;user-select:none;'>R&eacute;initialiser</span>\n";
                temp = temp + "      <span class='filtre-nb badge-count'>0</span>\n";
                temp = temp + "    </div>\n";
                temp = temp + "  </div>\n";
                temp = temp + "</div>\n";
                temp = temp + "<script>\n(function () {\n    const rootId = '" + idBloc + "';\n    const root = document.getElementById(rootId);\n    if (!root) return;\n\n    // Nettoyage en cas de rechargement AJAX (\u00E9vite les doublons de menus)\n    const menuId = 'menu_' + rootId;\n    const oldMenu = document.getElementById(menuId);\n    if (oldMenu && oldMenu.parentNode === document.body) {\n        oldMenu.remove();\n    }\n\n    const btn = root.querySelector('.dropdown-toggle');\n    const label = root.querySelector('.dropdown-label');\n    const menu = root.querySelector('.custom-dropdown-menu');\n    menu.id = menuId;\n\n    // D\u00C9PLACEMENT STRAT\u00C9GIQUE : On sort le menu de la modale vers le body\n    document.body.appendChild(menu);\n\n    // Cr\u00E9ation d'un conteneur dans le formulaire pour envoyer les donn\u00E9es au serveur\n    let hiddenContainer = document.createElement('div');\n    root.appendChild(hiddenContainer);\n\n    // On cherche maintenant les \u00E9l\u00E9ments DANS le menu d\u00E9plac\u00E9\n    const boxes = Array.from(menu.querySelectorAll(\"input[type='checkbox']\"));\n    const clearBtn = menu.querySelector('.clear-multi');\n    const badge = menu.querySelector('.badge-count');\n\n    function updateUI() {\n        const selected = boxes.filter(cb => cb.checked);\n        const count = selected.length;\n\n        // 1. Synchronisation avec le formulaire (cr\u00E9ation d'inputs invisibles)\n        hiddenContainer.innerHTML = '';\n        selected.forEach(cb => {\n            const input = document.createElement('input');\n            input.type = 'hidden';\n            input.name = cb.name;\n            input.value = cb.value;\n            hiddenContainer.appendChild(input);\n        });\n\n        // 2. Mise \u00E0 jour de l'affichage\n        if (count === 0) {\n            label.textContent = 'Choisir';\n        } else if (count === 1) {\n            label.textContent = selected[0].closest('label').querySelector('.cb-text').textContent.trim();\n        } else {\n            label.innerHTML = count + ' s&eacute;lectionn&eacute;s';\n        }\n        if(badge) badge.textContent = count;\n    }\n\n    function positionMenu() {\n        const rect = btn.getBoundingClientRect();\n        menu.style.width = rect.width + 'px';\n        menu.style.left = rect.left + 'px';\n        \n        // S'il n'y a pas assez de place en bas, on l'ouvre vers le haut !\n        const spaceBelow = window.innerHeight - rect.bottom;\n        const menuHeight = menu.offsetHeight || 290;\n        if (spaceBelow < menuHeight && rect.top > menuHeight) {\n            menu.style.top = 'auto';\n            menu.style.bottom = (window.innerHeight - rect.top + 4) + 'px';\n        } else {\n            menu.style.bottom = 'auto';\n            menu.style.top = (rect.bottom + 4) + 'px';\n        }\n    }\n\n    btn.addEventListener('click', (e) => {\n        e.stopPropagation();\n        if(!menu.classList.contains('show')) {\n             menu.style.display = 'block'; // Necessaire pour mesurer la hauteur r\u00E9elle avant affichage final\n             positionMenu();\n             menu.classList.add('show');\n             root.classList.add('open');\n        } else {\n             menu.classList.remove('show');\n             root.classList.remove('open');\n             setTimeout(() => menu.style.display = 'none', 150);\n        }\n    });\n\n    // Fermer le menu en cas de d\u00E9filement (scroll) dans la modale ou la page\n    document.addEventListener('scroll', (e) => {\n        if (menu.contains(e.target)) return; // Autoriser le scroll \u00E0 l'int\u00E9rieur du menu lui-m\u00EAme\n        if (menu.classList.contains('show')) {\n            menu.classList.remove('show');\n            root.classList.remove('open');\n            setTimeout(() => menu.style.display = 'none', 150);\n        }\n    }, true);\n\n    boxes.forEach(cb => {\n        cb.addEventListener('change', updateUI);\n    });\n\n    if (clearBtn) {\n        clearBtn.addEventListener('click', (e) => {\n            e.stopPropagation();\n            boxes.forEach(cb => cb.checked = false);\n            updateUI();\n        });\n    }\n\n    document.addEventListener('click', (e) => {\n        if (!root.contains(e.target) && !menu.contains(e.target)) {\n            menu.classList.remove('show');\n            root.classList.remove('open');\n            setTimeout(() => menu.style.display = 'none', 150);\n        }\n    });\n\n    updateUI();\n})();\n</script>\n";
                setHtml(temp);
                return;
            }
            temp = "<select name='" + getNom() + "' class='" + getCss() + "' id='" + getNom() + "' " + getAutre() + ">";
            if (this.valeurBrute != null && this.valeurBrute.Length > 0)
            {
                temp = makeHtmlValeur(temp);
            }
            if (isEstVide()) temp = temp + "<option value='' multi-lang>(Vide)</option>";
            if (getBase() != null && (getBase()).Length > 0)
            {
                temp = temp + "<option value='" + constante.ConstanteAffichage.asterisque + "'>Tous</option>";
                for (int i = 0; i < (getBase()).Length; i++)
                {
                    string champValeur = JString.valueOf(
                        CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                    string champAffiche = JString.valueOf(
                        CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                    string selected = "";
                    if ((getValeur() == null || getValeur().isEmpty()) && getDefaultSelected() != null)
                    {
                        if (champValeur.equalsIgnoreCase(getDefaultSelected()))
                        {
                            selected = "selected";
                        }
                    }
                    else if (champValeur.equalsIgnoreCase(getValeur()))
                    {
                        selected = "selected";
                    }
                    temp = temp + "<option value='" + champValeur + "' " + selected + ">" + champAffiche + "</option>";
                }
            }
            temp = temp + "</select>";
            setHtml(temp);
        }

        private string buildRadioChip(string nom, string valeurBrute, string labelBrut, bool @checked)
        {
            string valeur = escapeHtml(valeurBrute);
            string label = escapeHtml(labelBrut);
            StringBuilder sb = new StringBuilder();
            sb.append("  <label class='radio-chip-item'>\n");
            sb.append("    <input type='radio' name='").append(nom).append("' value='").append(valeur)
                .append("' class='hidden-radio'").append(@checked ? " checked" : "").append(">\n");
            sb.append("    <span class='chip-content'>\n");
            sb.append("      <span class='chip-text'>").append(label).append("</span>\n");
            sb.append("      <span class='chip-check'><i class='material-symbols-rounded'>check_circle</i></span>\n");
            sb.append("    </span>\n");
            sb.append("  </label>\n");
            return sb.toString();
        }

        public override void makeHtmlInsert()
        {
            string temp = "";
            if (getEstRadio())
            {
                temp = temp + "<style>\n  .radio-chip-group {\n    display: flex;\n    flex-wrap: wrap;\n    gap: 8px;\n  }\n  .radio-chip-item {\n    position: relative;\n    display: inline-flex;\n    cursor: pointer;\n  }\n  .radio-chip-item .hidden-radio {\n    position: absolute;\n    opacity: 0;\n    width: 0;\n    height: 0;\n    margin: 0;\n  }\n  .radio-chip-item .chip-content {\n    display: flex;\n    align-items: center;\n    gap: 8px;\n    height: 36px;\n    box-sizing: border-box;\n    padding: var(--Bases-4-space-2, 8px) var(--Bases-4-space-3, 12px);\n    border: 1px solid var(--Border, #f3f4f4);\n    border-radius: var(--radius-r2, 8px);\n    background: #ffffff;\n    transition: border-color 0.15s ease, padding 0.15s ease;\n    user-select: none;\n  }\n  .radio-chip-item .chip-text {\n    font-family: 'DM Sans', sans-serif;\n    font-weight: 400;\n    font-size: 14px;\n    line-height: normal;\n    color: var(--Text-text-primary, #1c1f21);\n    white-space: nowrap;\n  }\n  .radio-chip-item .chip-check {\n    display: none;\n    align-items: center;\n    justify-content: center;\n    width: 16px;\n    height: 16px;\n    font-size: 16px;\n    color: var(--Primaire-blue-main-color, #2b68d9);\n    flex-shrink: 0;\n  }\n  .radio-chip-item .hidden-radio:checked ~ .chip-content {\n    border: 2px solid var(--Primaire-blue-main-color, #2b68d9);\n    padding: calc(var(--Bases-4-space-2, 8px) - 1px) calc(var(--Bases-4-space-3, 12px) - 1px);\n  }\n  .radio-chip-item .hidden-radio:checked ~ .chip-content .chip-check {\n    display: flex;\n  }\n  .radio-chip-item .hidden-radio:focus-visible ~ .chip-content {\n    outline: 2px solid var(--Primaire-blue-main-color, #2b68d9);\n    outline-offset: 2px;\n  }\n</style>\n";
                List<string> selected = parseSelectedValues(getValeur());
                bool hasSelection = !selected.isEmpty();
                temp = temp + "<div class='radio-chip-group' id='" + getNom() + "_radio'>\n";
                if (getBase() != null && (getBase()).Length > 0)
                {
                    for (int i = 0; i < (getBase()).Length; i++)
                    {
                        bool @checked; string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                        string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                        if (hasSelection)
                        {
                            @checked = selected.contains(champValeur);
                        }
                        else
                        {
                            @checked = (getDefaultSelected() != null && champValeur.equalsIgnoreCase(getDefaultSelected()));
                        }
                        temp = temp + buildRadioChip(getNom(), champValeur, champAffiche, @checked);
                    }
                }
                else if (getValeurBrute() != null && (getValeurBrute()).Length > 0)
                {
                    for (int i = 0; i < (getValeurBrute()).Length; i++)
                    {
                        bool @checked; string champAffiche = JString.valueOf(getValeurBrute()[i]);
                        string champValeur = (getColValeurBrute() != null && i < (getColValeurBrute()).Length) ? getColValeurBrute()[i] : champAffiche;
                        if (hasSelection)
                        {
                            @checked = selected.contains(champValeur);
                        }
                        else
                        {
                            @checked = (getDefaultSelected() != null && champValeur.equalsIgnoreCase(getDefaultSelected()));
                        }
                        temp = temp + buildRadioChip(getNom(), champValeur, champAffiche, @checked);
                    }
                }
                temp = temp + "</div>\n";
                setHtmlInsert(temp);
                return;
            }
            if (getEstMultiple())
            {
                temp = temp + "<style>\n\n.filtre-nb.badge-count {\n  text-align: center;\n}\n  .dropdown.multiselect-checkbox {\n    margin: 0;\n    position: relative;\n    width: 100%;\n  }\n  .btn.btn-secondary.btn-small.dropdown-toggle {\n    padding: var(--Bases-4-space-2, 8px) var(--Bases-4-space-3, 12px);\n    height: 34px;\n    width: 100%;\n    display: flex;\n    align-items: center;\n    justify-content: space-between;\n  }\n  .dropdown-toggle .arrow-icon {\n    transition: transform 0.3s ease;\n  }\n  .multiselect-checkbox.open .dropdown-toggle .arrow-icon {\n    transform: rotate(180deg);\n  }\n  /* Menu flottant avec position FIXED pour sortir de la modale */\n  .custom-dropdown-menu {\n    display: none;\n    position: fixed; /* <-- LE SECRET EST L\u00C0 */\n    background: #ffffff;\n    border: 1px solid var(--Border, #E5E7EB);\n    border-radius: 12px;\n    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.15);\n    z-index: 999999; /* Toujours au premier plan */\n    overflow: hidden;\n  }\n  .custom-dropdown-menu.show {\n    display: block;\n    animation: fadeInMenu 0.15s ease-out;\n  }\n  @keyframes fadeInMenu {\n    from { opacity: 0; transform: translateY(-5px); }\n    to { opacity: 1; transform: translateY(0); }\n  }\n  .checkbox-list-wrapper {\n    max-height: 220px;\n    overflow-y: auto;\n    display: flex;\n    flex-direction: column;\n    gap: 12px;\n    padding: 16px;\n  }\n  .custom-dropdown-item {\n    display: flex;\n    align-items: center;\n    gap: 12px;\n    cursor: pointer;\n    margin: 0;\n  }\n  .hidden-cb {\n    position: absolute;\n    opacity: 0;\n    cursor: pointer;\n    height: 0;\n    width: 0;\n  }\n  .custom-cb {\n    width: 22px;\n    height: 22px;\n    border-radius: 6px;\n    border: 1.5px solid var(--Onyx-200, #9b9ea0);\n    display: flex;\n    align-items: center;\n    justify-content: center;\n    transition: all 0.2s ease;\n    background: white;\n    flex-shrink: 0;\n  }\n  .cb-text {\n    font-size: 14px;\n    color: var(--Onyx-700, #1c1f21);\n    font-weight: 500;\n    user-select: none;\n  }\n  .custom-cb .check-icon {\n    font-size: 16px;\n    color: white;\n    opacity: 0;\n    transform: scale(0.5);\n    transition: all 0.2s cubic-bezier(0.4, 0, 0.2, 1);\n  }\n  .hidden-cb:checked ~ .custom-cb {\n    background-color: var(--Primaire-blue-main-color, #2b68d9);\n    border-color: var(--Primaire-blue-main-color, #2b68d9);\n  }\n  .hidden-cb:checked ~ .custom-cb .check-icon {\n    opacity: 1;\n    transform: scale(1);\n  }\n  .checkbox-list-wrapper::-webkit-scrollbar { width: 6px; }\n  .checkbox-list-wrapper::-webkit-scrollbar-thumb { background-color: var(--Onyx-100, #c3c5c6); border-radius: 4px; }\n</style>\n";
                string idBloc = getNom() + "_ms";
                List<string> selected = parseSelectedValues(getValeur());
                temp = temp + "<div class='dropdown multiselect-checkbox' id='" + idBloc + "'>\n";
                temp = temp + "  <button type='button' class='btn btn-secondary btn-small dropdown-toggle' aria-expanded='false'>\n";
                temp = temp + "    <span class='dropdown-label'>Choisir</span><i class='material-symbols-rounded arrow-icon'>expand_more</i>\n";
                temp = temp + "  </button>\n";
                temp = temp + "  <div class='custom-dropdown-menu'>\n";
                temp = temp + "    <div class='checkbox-list-wrapper'>\n";
                if (isEstVide())
                {
                    temp = temp + "      <label class='custom-dropdown-item'>\n";
                    temp = temp + "        <input type='checkbox' name='" + getNom() + "' value='' class='hidden-cb' " + (selected.contains("") ? "checked" : "") + ">\n";
                    temp = temp + "        <span class='custom-cb'><i class='material-symbols-rounded check-icon'>check</i></span>\n";
                    temp = temp + "        <span class='cb-text'>(Vide)</span>\n";
                    temp = temp + "      </label>\n";
                }
                if (getBase() != null && (getBase()).Length > 0)
                {
                    for (int i = 0; i < (getBase()).Length; i++)
                    {
                        string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                        string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                        bool @checked = selected.contains(champValeur);
                        temp = temp + "      <label class='custom-dropdown-item'>\n";
                        temp = temp + "        <input type='checkbox' name='" + getNom() + "' value='" + escapeHtml(champValeur) + "' class='hidden-cb' " + (@checked ? "checked" : "") + ">\n";
                        temp = temp + "        <span class='custom-cb'><i class='material-symbols-rounded check-icon'>check</i></span>\n";
                        temp = temp + "        <span class='cb-text'>" + escapeHtml(champAffiche) + "</span>\n";
                        temp = temp + "      </label>\n";
                    }
                }
                temp = temp + "    </div>\n";
                temp = temp + "    <div class='dropdown-action-row' style='display:flex;align-items:center;justify-content:space-between;padding:12px 16px;border-top:1px solid var(--Onyx-050, #ebebec);'>\n";
                temp = temp + "      <span class='reset-link clear-multi' style='color:var(--Primaire-blue-main-color, #2b68d9);font-size:14px;font-weight:600;cursor:pointer;user-select:none;'>R&eacute;initialiser</span>\n";
                temp = temp + "      <span class='filtre-nb badge-count'>0</span>\n";
                temp = temp + "    </div>\n";
                temp = temp + "  </div>\n";
                temp = temp + "</div>\n";
                temp = temp + "<script>\n(function () {\n    const rootId = '" + idBloc + "';\n    const root = document.getElementById(rootId);\n    if (!root) return;\n\n    // Nettoyage en cas de rechargement AJAX (\u00E9vite les doublons de menus)\n    const menuId = 'menu_' + rootId;\n    const oldMenu = document.getElementById(menuId);\n    if (oldMenu && oldMenu.parentNode === document.body) {\n        oldMenu.remove();\n    }\n\n    const btn = root.querySelector('.dropdown-toggle');\n    const label = root.querySelector('.dropdown-label');\n    const menu = root.querySelector('.custom-dropdown-menu');\n    menu.id = menuId;\n\n    // D\u00C9PLACEMENT STRAT\u00C9GIQUE : On sort le menu de la modale vers le body\n    document.body.appendChild(menu);\n\n    // Cr\u00E9ation d'un conteneur dans le formulaire pour envoyer les donn\u00E9es au serveur\n    let hiddenContainer = document.createElement('div');\n    root.appendChild(hiddenContainer);\n\n    // On cherche maintenant les \u00E9l\u00E9ments DANS le menu d\u00E9plac\u00E9\n    const boxes = Array.from(menu.querySelectorAll(\"input[type='checkbox']\"));\n    const clearBtn = menu.querySelector('.clear-multi');\n    const badge = menu.querySelector('.badge-count');\n\n    function updateUI() {\n        const selected = boxes.filter(cb => cb.checked);\n        const count = selected.length;\n\n        // 1. Synchronisation avec le formulaire (cr\u00E9ation d'inputs invisibles)\n        hiddenContainer.innerHTML = '';\n        selected.forEach(cb => {\n            const input = document.createElement('input');\n            input.type = 'hidden';\n            input.name = cb.name;\n            input.value = cb.value;\n            hiddenContainer.appendChild(input);\n        });\n\n        // 2. Mise \u00E0 jour de l'affichage\n        if (count === 0) {\n            label.textContent = 'Choisir';\n        } else if (count === 1) {\n            label.textContent = selected[0].closest('label').querySelector('.cb-text').textContent.trim();\n        } else {\n            label.innerHTML = count + ' s&eacute;lectionn&eacute;s';\n        }\n        if(badge) badge.textContent = count;\n    }\n\n    function positionMenu() {\n        const rect = btn.getBoundingClientRect();\n        menu.style.width = rect.width + 'px';\n        menu.style.left = rect.left + 'px';\n        \n        // S'il n'y a pas assez de place en bas, on l'ouvre vers le haut !\n        const spaceBelow = window.innerHeight - rect.bottom;\n        const menuHeight = menu.offsetHeight || 290;\n        if (spaceBelow < menuHeight && rect.top > menuHeight) {\n            menu.style.top = 'auto';\n            menu.style.bottom = (window.innerHeight - rect.top + 4) + 'px';\n        } else {\n            menu.style.bottom = 'auto';\n            menu.style.top = (rect.bottom + 4) + 'px';\n        }\n    }\n\n    btn.addEventListener('click', (e) => {\n        e.stopPropagation();\n        if(!menu.classList.contains('show')) {\n             menu.style.display = 'block'; // Necessaire pour mesurer la hauteur r\u00E9elle avant affichage final\n             positionMenu();\n             menu.classList.add('show');\n             root.classList.add('open');\n        } else {\n             menu.classList.remove('show');\n             root.classList.remove('open');\n             setTimeout(() => menu.style.display = 'none', 150);\n        }\n    });\n\n    // Fermer le menu en cas de d\u00E9filement (scroll) dans la modale ou la page\n    document.addEventListener('scroll', (e) => {\n        if (menu.contains(e.target)) return; // Autoriser le scroll \u00E0 l'int\u00E9rieur du menu lui-m\u00EAme\n        if (menu.classList.contains('show')) {\n            menu.classList.remove('show');\n            root.classList.remove('open');\n            setTimeout(() => menu.style.display = 'none', 150);\n        }\n    }, true);\n\n    boxes.forEach(cb => {\n        cb.addEventListener('change', updateUI);\n    });\n\n    if (clearBtn) {\n        clearBtn.addEventListener('click', (e) => {\n            e.stopPropagation();\n            boxes.forEach(cb => cb.checked = false);\n            updateUI();\n        });\n    }\n\n    document.addEventListener('click', (e) => {\n        if (!root.contains(e.target) && !menu.contains(e.target)) {\n            menu.classList.remove('show');\n            root.classList.remove('open');\n            setTimeout(() => menu.style.display = 'none', 150);\n        }\n    });\n\n    updateUI();\n})();\n</script>\n";
                setHtmlInsert(temp);
                return;
            }
            temp = "<select name=" + getNom() + " class=" + getCss() + " id=" + getNom() + " " + getAutre() + " >";
            if (this.valeurBrute != null && this.valeurBrute.Length > 0)
            {
                temp = makeHtmlValeur(temp);
            }
            if (isEstVide()) temp = temp + "<option value='' multi-lang>(Vide)</option>";
            if (getBase() != null && (getBase()).Length > 0)
            {
                for (int i = 0; i < (getBase()).Length; i++)
                {
                    string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                    string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                    string selected = "";
                    if ((getValeur() == null || getValeur().compareToIgnoreCase("") == 0) && getDefaultSelected() != null)
                    {
                        if (champValeur.compareToIgnoreCase(getDefaultSelected()) == 0)
                        {
                            selected = "selected";
                        }
                    }
                    else if (champValeur.compareToIgnoreCase(getValeur()) == 0)
                    {
                        selected = "selected";
                    }
                    temp = temp + "<option value='" + champValeur + "' " + selected + " multi-lang>" + champAffiche + "</option>";
                }
            }
            temp = temp + "</select>";
            setHtmlInsert(temp);
        }

        public virtual void ajouterValeur(string[] valeur, string[] affiche)
        {
            setColValeurBrute(valeur);
            setValeurBrute((object[])affiche);
        }

        public virtual void setColAffiche(string colAffiche)
        {
            this.colAffiche = colAffiche;
        }

        public virtual string getColAffiche()
        {
            if (this.colAffiche == null)
            {
                if (getSingleton() != null)
                {
                    return getSingleton().getFieldList()[1].getName();
                }
                return getColValeur();
            }
            return this.colAffiche;
        }

        public virtual void setColValeur(string colValeur)
        {
            this.colValeur = colValeur;
        }

        public virtual string getColValeur()
        {
            if (this.colValeur == null &&
                getBase() != null && (getBase()).Length > 0)
            {
                return getBase()[0].getAttributIDName();
            }
            return this.colValeur;
        }

        public virtual void setSingleton(ClassMAPTable singleton)
        {
            this.singleton = singleton;
        }

        public virtual ClassMAPTable getSingleton()
        {
            return this.singleton;
        }

        public virtual void setValeurBrute(object[] valeurBrute)
        {
            this.valeurBrute = valeurBrute;
        }

        public virtual object[] getValeurBrute()
        {
            return this.valeurBrute;
        }

        public virtual void setColValeurBrute(string[] colValeurBrute)
        {
            this.colValeurBrute = colValeurBrute;
        }

        public virtual string[] getColValeurBrute()
        {
            return this.colValeurBrute;
        }

        public virtual void setDefaultSelected(string defaultSelected)
        {
            setDefaut(defaultSelected);
        }

        public virtual string getDefaultSelected()
        {
            return getDefaut();
        }

        public virtual void setApresW(string apresW)
        {
            this.apresW = apresW;
        }

        private static string escapeHtml(string value)
        {
            if (value == null) return "";
            return value.replace("&", "&amp;")
                .replace("<", "&lt;")
                .replace(">", "&gt;")
                .replace("\"", "&quot;")
                .replace("'", "&#39;");
        }

        private List<string> parseSelectedValues(string raw)
        {
            List<string> res = new List<string>();
            if (raw == null || raw.trim().isEmpty())
            {
                return res;
            }
            string cleaned = raw.replace("'", "");
            string[] parts = cleaned.split("[,;]");
            foreach (string p in parts)
            {
                if (p != null && !p.trim().isEmpty())
                {
                    res.add(p.trim());
                }
            }
            return res;
        }

        public virtual string getApresW()
        {
            return this.apresW;
        }

        public virtual void makeListeStatut()
        {
            string[] affiche = { "ENC", "EFA", "ECD", "STG" };
            string[] valeur = { "ENC", "EFA", "ECD", "STG" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeTypeInterneExterne()
        {
            string[] affiche = { "Interne", "Externe" };
            string[] valeur = { "interne", "externe" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeString(string[] aaffiche, string[] value)
        {
            string[] affiche = aaffiche;
            string[] valeur = value;
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeTypeDeplacementArrive()
        {
            string[] affiche = { "Final", "Intermediaire", "Retour" };
            string[] valeur = { "Final", "Intermediaire", "Retour" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeTypeRoute()
        {
            string[] affiche = { "Ville", "Route" };
            string[] valeur = { "0", "1" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeEnquete()
        {
            string[] affiche = { "Pris en charge", "Rejeter" };
            string[] valeur = { "0", "1" };
            setValeurBrute((object[])affiche);
            setColValeurBrute(valeur);
        }

        public virtual void makeListeFromArray(string afficher, string val, ClassMAPTable[] array)
        {
            try
            {
                MethodInfo valeurAffiche = JClass.getMethod(array[0].GetType(), "get" + Utilitaire.convertDebutMajuscule(afficher));
                MethodInfo valeurVal = JClass.getMethod(array[0].GetType(), "get" + Utilitaire.convertDebutMajuscule(val));
                string[] affiche = new string[array.Length];
                string[] valeur = new string[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    affiche[i] = (string)valeurAffiche.invoke(array[i], null);
                    valeur[i] = (string)valeurVal.invoke(array[i], null);
                }
                setValeurBrute((object[])affiche);
                setColValeurBrute(valeur);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("method get" + Utilitaire.convertDebutMajuscule(afficher) + " get" + Utilitaire.convertDebutMajuscule(val) + " introuvable");
            }
        }

        public virtual void setDeroulanteDependante(Liste autre, string nomColonneFiltreAutre, string @event)
        {
            string evenement = "onblur";
            if (@event != null && @event.compareToIgnoreCase("") != 0) evenement = @event;
            setAutre(" " + getAutre() + " " + evenement + "=\"dependante(this.value,'" + autre.getNom() + "','" + autre.getSingleton().getNomTable() + "','" + autre
                .getSingleton().GetType().getName() + "','" + nomColonneFiltreAutre + "','" + autre.getColValeur() + "','" + autre.getColAffiche() + "')\"");
        }

        public virtual void setDeroulanteDependante(Formulaire formu, string autre, string nomColonneFiltreAutre, string @event)
        {
            Liste c = (Liste)formu.getChamp(autre);
            setDeroulanteDependante(c, nomColonneFiltreAutre, @event);
        }

        public virtual void setDeroulanteDependanteAvecTiret(Liste autre, string nomColonneFiltreAutre, string @event, bool esttiret)
        {
            string evenement = "onblur";
            if (@event != null && @event.compareToIgnoreCase("") != 0) evenement = @event;
            setAutre(getAutre() + " " + evenement + "=\"dependantewithtiret(this.value,'" + autre.getNom() + "','" + autre.getSingleton().getNomTable() + "','" + autre
                .getSingleton().GetType().getName() + "','" + nomColonneFiltreAutre + "','" + autre.getColValeur() + "','" + autre.getColAffiche() + "','" + JString.valueOf(esttiret) + "')\"");
        }

        public override void makeHtmlInsertTableau(int indice)
        {
            string temp = "";
            temp = "<select name=" + getNom() + " class=" + getCss() + " id=" + getNom() + " " + getAutre() + " >";
            if (this.valeurBrute != null && this.valeurBrute.Length > 0)
            {
                temp = makeHtmlValeur(temp);
            }
            if (getBase() != null && (getBase()).Length > 0)
            {
                for (int i = 0; i < (getBase()).Length; i++)
                {
                    string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                    string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                    string selected = "";
                    if ((getValeur() == null || getValeur().compareToIgnoreCase("") == 0) && getDefaultSelected() != null)
                    {
                        if (champValeur.compareToIgnoreCase(getDefaultSelected()) == 0)
                        {
                            selected = "selected";
                        }
                    }
                    else if (champValeur.compareToIgnoreCase(getValeur()) == 0)
                    {
                        selected = "selected";
                    }
                    temp = temp + "<option value='" + champValeur + "' " + selected + ">" + champAffiche + "</option>";
                }
            }
            temp = temp + "</select>";
            setHtmlTableauInsert(temp);
        }

        public virtual string makeHtmlTabInsert(int indice)
        {
            string temp = "";
            temp = "<select name=" + getNom() + "_" + indice + " class=" + getCss() + " id=" + getNom() + "_" + indice + " " + getAutre() + " >";
            if (this.valeurBrute != null && this.valeurBrute.Length > 0)
            {
                temp = makeHtmlValeur(temp);
            }
            if (getBase() != null && (getBase()).Length > 0)
            {
                for (int i = 0; i < (getBase()).Length; i++)
                {
                    string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                    string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                    string selected = "";
                    if ((getValeur() == null || getValeur().compareToIgnoreCase("") == 0) && getDefaultSelected() != null)
                    {
                        if (champValeur.compareToIgnoreCase(getDefaultSelected()) == 0)
                        {
                            selected = "selected";
                        }
                    }
                    else if (champValeur.compareToIgnoreCase(getValeur()) == 0)
                    {
                        selected = "selected";
                    }
                    temp = temp + "<option value='" + champValeur + "' " + selected + ">" + champAffiche + "</option>";
                }
            }
            temp = temp + "</select>";
            setHtmlTableauInsert(temp);
            return temp;
        }

        public virtual string makeHtmlTabInsert(int indice, string valeur)
        {
            string temp = "";
            setValeur(valeur);
            temp = "<select name=" + getNom() + "_" + indice + " class=" + getCss() + " id=" + getNom() + "_" + indice + " " + getAutre() + " >";
            if (this.valeurBrute != null && this.valeurBrute.Length > 0)
            {
                temp = makeHtmlValeur(temp);
            }
            if (getBase() != null && (getBase()).Length > 0)
            {
                for (int i = 0; i < (getBase()).Length; i++)
                {
                    string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                    string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                    string selected = "";
                    if ((getValeur() == null || getValeur().compareToIgnoreCase("") == 0) && getDefaultSelected() != null)
                    {
                        if (champValeur.compareToIgnoreCase(getDefaultSelected()) == 0)
                        {
                            selected = "selected";
                        }
                    }
                    else if (champValeur.compareToIgnoreCase(getValeur()) == 0)
                    {
                        selected = "selected";
                    }
                    temp = temp + "<option value='" + champValeur + "' " + selected + ">" + champAffiche + "</option>";
                }
            }
            temp = temp + "</select>";
            setHtmlTableauInsert(temp);
            return temp;
        }

        public override string getHtmlTableauInsert(int i, string valeur)
        {
            return makeHtmlTabInsert(i, valeur);
        }
    }
}
