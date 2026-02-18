# Wat kan nog verbeterd worden?

- Momenteel zijn er geen testen aanwezig. Het toevoegen van unit tests zou de betrouwbaarheid van de code kunnen verbeteren.
- Nu wordt de assumptie gemaakt dat de input altijd in 1 keer ingelezen kan worden. Bij grote bestanden zal het inlezen aangepast moeten worden om geheugenproblemen te voorkomen.
- Het resultaat kan weggeschreven worden naar een bestand in plaats van alleen maar geprint te worden.
- Na het inlezen van de file blijft deze in het geheugen staan. Het zou beter zijn om deze te verwijderen zodra deze niet meer nodig is.
- Het uitschrijven maakt nu vaak gebruik van string concatenatie. Dit kan efficiënter gedaan worden met behulp van een StringBuilder of door gebruik te maken van een buffer.
- Het tussentijds loggen kan een performantie impact hebben, ookal wordt de logging niet getoond.
- Om efficienter te zoeken zijn keuzes gemaakt waardoor er meer geheugen gebruikt wordt

# Tijd aan deze oefening besteed: ong. 2 uur
