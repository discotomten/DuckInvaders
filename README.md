[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/TyBvFPPq)
# .net25-oop-group
Grupparbete för första kursen - Grupp H2O


# Duck Invaders

## Om spelet
Duck Invaders är ett tvådimensionellt enpersonsskjutarspel där spelaren kontrollerar en avatar. Avataren kan flyttas horisontellt längst ner på skärmen och kan skjuta kulor på fienderna, vilka i spelet består av olika ankor som också skjuter kulor. 
Målet är att skjuta samtliga ankor inom tidsgränsen på 30 sekunder, samtidigt som spelaren behöver akta sig från ankornas kulor. Ankorna har olika typer av attacker och gör olika mycket skada. En sorts anka blir med jämna mellanrum osynlig, men fortsätter ändå skjuta kulor.

Spelaren samlar poäng genom att skjuta ankor. Vid tillräckligt många poäng för att kvalificiera sig till en toppnotering i Highscore-listan får spelaren efter avslutat spel möjlighet att skriva in sitt namn för att sedan läggas till i Highscore-listan.

### Valmöjligheter i spelet
När programmet startas kommer spelaren till en meny där det finns fyra valmöjligheter:
* Start game 
* Change Avatar
* Change Game Background
* View List of Highscores
* Exit



Val i menyn görs genom att använda uppåtpil/nedåtpil på tangentbordet och bekräfta val genom att trycka 'Enter'.

I **Change Avatar** finns möjlighet att välja vilken avatar spelaren använder. Valen som finns är en gädda (Pike), katt (Cat) eller riddare (Knight).

I **Change Game Background** finns möjlighet att välja vilken bakgrund spelet ska ha; en damm (Pond), rymden (Space) eller en öken (Desert).

I **View List of Highscores** kan spelaren se de tidigare bästa spelomgångsresultaten.

---

## Demo av spelet
[DuckInvaders_Demo](https://github.com/user-attachments/assets/9146ffd4-7998-441c-acc5-df3d64294855)

---

## Så här installerar och spelar du spelet
### 1. Installera .NET SDK
Om du inte redan har det, ladda ner .NET SDK:  
https://dotnet.microsoft.com/download

### 2. Klona projektet  
Öppna valfri terminal (Kommandotolken/Powershell/Terminal och kör:

``` bash
git clone https://github.com/EduEdugrade/net25-kurs-1-grupparbete-h2o.git
```
### 3. Gå till projektmappen
Navigera till mappen som innehåller projektet t.ex:
``` bash
cd net25-kurs-1-grupparbete-h2o/DuckInvaders
```
### 4. Kör programmet med:
``` bash
dotnet run
```
### Spelkontroller:
- Välj **Start Game** i menyn för att börja spela.
- **Högerpiltangent** för att röra sig till höger och **Vänsterpiltangent** för att röra sig till vänster.
- **Space** för att skjuta på fienderna.
- **Esc** för att avbryta spelet och gå tillbaka till menyn.

---

## Teknisk info
Spelet är utvecklat i MonoGame, ett open-source-ramverk för både 2D och 3D-spelutveckling baserat på XNA-arkitekturen.  
### Huvudpunkter om MonoGame:  
- Cross-platform: Ska i teorin fungerar på Windows, macOS, Linux, Android, IOS och konsoler, datorer som använder **ARM-arkitekturen kan stöta på problem ibland**.
- Använder en klassisk game loop med **Update()** och **Draw()**.
- Asset-hantering via en **Content-Pipeline(bilder, ljud, fonts, etc)**.
### Tekniska delar i det här projektet:
- Sprites renderas med **SpriteBatch**.
- Input läses via **Keyboard.GetState()**.
- Använder en enum-baserad **GameState-lösning** för (Playing/Menu/GameOver etc).
- Ljud spelas med en **MediaPlayer** eller **SoundEffect**.
- Logik, fysik och grafik uppdateras med den interna **MonoGame-loopen**.  

---
