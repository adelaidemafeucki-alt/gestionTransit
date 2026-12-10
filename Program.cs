using Gestion_transit.Services;
using Gestion_transit.Menus;

var auth = new Authentification();
new MenuConnexion(auth).Connexion();
var menuStatistiques = new MenuStatistique(colis);
var menuPrincipal = new MenuPrincipal();
var menuRecherche = new MenuRechercheColis(colis);