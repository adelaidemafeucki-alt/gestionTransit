using Gestion_transit.Services;
using Gestion_transit.Menus;

var auth = new Authentification();
new MenuConnexion(auth).Connexion();