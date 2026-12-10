namespace GestionTransit.Models;

public enum StatutColis { Enregistre, EnTransit, Arrive, Livre }
public enum StatutPaiement { NonPaye, Paye }
public enum ModePaiement { Especes, VirementBancaire, OrangeMoney, MTNMoney }
public enum TypePort { PortPaye, PortDu }
public enum RoleUtilisateur { Administrateur, Agent }
