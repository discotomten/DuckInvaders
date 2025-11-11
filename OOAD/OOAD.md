# Analys och Design av DuckInvaders

## Analys
Spelet fungerar så att användaren skjuter på och försöker eliminera fiende-ankor. Användaren flyttar sin avatar i sidled  
genom att använda piltangenter och skjuter på fiende-ankor genom att trycka på mellanslagstangenten (Space). Fiende-  
ankorna ska i sin tur skjuta på användaren. När en fiende-anka skjuts och tappar tillräckligt med hälsa elimineras den.  
När användarens avatar träffas tappar den hälsa, och slutligen ett liv. När alla liv är använda avslutas spelet.

Användaren ska också kunna registrera sitt namn för att ett topp 10-resultat ska registreras i en high score-lista.  

Vid start av spelet ska användaren kunna välja vad hen vill göra i en menylista: - starta spelet, göra val vad gäller  
vissa inställningar, se high scorelista eller avsluta spelet.

De aktörer, use cases och objekt/koncept som spelet är tänkt att innehålla visas och beskrivs i följande bild:

![Analys&Design.png](Analys%26Design.png)


## Design
Programmet kommer att använda ramverket från MonoGame som stöd för att skapa spelets grafik. MonoGame har valts som  
ramverk eftersom det är kompatibelt med C#, är bra för att skapa enklare 2D-grafik samtidigt som det inte är alltför  
omfattande.

Eftersom MonoGame tillhandahåller mallar för att underlätta att skapa spel kommer mall att användas och kompletteras  
med den logik som behövs för att spelet ska kunna fungera som tänkt.

I följande klassdiagram visas de inbördes förhållandena mellan klasserna samt de variabler och metoder som respektive  
klass är tänkt att innehålla:

![Class diagram.png](Class%20diagram.png)

Klassen Duck är tänkt att vara en abstrakt klass med attribut och metoder, vilken de övriga Duck-klasserna ärver.  
Många av klasserna interagerar med varandra. Ett exempel är high score-listan, vilken skapar en lista av Score, som i  
sin tur innehåller information om spelarens namn och poäng under spelomgången.



