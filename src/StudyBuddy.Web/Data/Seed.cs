using StudyBuddy.Web.Models;
using StudyBuddy.Web.Utils;

namespace StudyBuddy.Web.Data;

public static class Seed
{
    public static void Init(StudyDbContext db)
    {
        if (db.Users.Any() == false)
        {
            db.Users.Add(new User { Username = "mario", Password = PasswordHasher.CreaHash("password123") });
            db.Users.Add(new User { Username = "giulia", Password = PasswordHasher.CreaHash("giulia2008") });
            db.SaveChanges();
        }

        if (db.Decks.Count() > 0) return;

        var storia = new Deck { Name = "Risorgimento", Materia = "Storia", Descrizione = "Date e personaggi dell'unità d'Italia" };
        storia.Cards.Add(new Card { Front = "In che anno è stata proclamata l'Unità d'Italia?", Back = "1861" });
        storia.Cards.Add(new Card { Front = "Chi guidò la spedizione dei Mille?", Back = "Giuseppe Garibaldi" });
        storia.Cards.Add(new Card { Front = "Primo re d'Italia", Back = "Vittorio Emanuele II" });
        storia.Cards.Add(new Card { Front = "Chi era il primo ministro del Regno di Sardegna nel 1852?", Back = "Camillo Benso, conte di Cavour" });
        storia.Cards.Add(new Card { Front = "In che anno Roma diventa capitale?", Back = "1871" });
        storia.Cards.Add(new Card { Front = "Fondatore della Giovine Italia", Back = "Giuseppe Mazzini" });

        var scienze = new Deck { Name = "La cellula", Materia = "Scienze", Descrizione = "Biologia - primo quadrimestre" };
        scienze.Cards.Add(new Card { Front = "Qual è la \"centrale energetica\" della cellula?", Back = "Il mitocondrio" });
        scienze.Cards.Add(new Card { Front = "Dove si trova il DNA nelle cellule eucariote?", Back = "Nel nucleo" });
        scienze.Cards.Add(new Card { Front = "Organulo della fotosintesi", Back = "Cloroplasto" });
        scienze.Cards.Add(new Card { Front = "Cosa produce i ribosomi?", Back = "Il nucleolo" });
        scienze.Cards.Add(new Card { Front = "Cellula senza nucleo", Back = "Procariote" });

        var inglese = new Deck { Name = "Irregular verbs", Materia = "Inglese", Descrizione = "Paradigmi da sapere a memoria" };
        inglese.Cards.Add(new Card { Front = "to go", Back = "go - went - gone" });
        inglese.Cards.Add(new Card { Front = "to bring", Back = "bring - brought - brought" });
        inglese.Cards.Add(new Card { Front = "to catch", Back = "catch - caught - caught" });
        inglese.Cards.Add(new Card { Front = "to teach", Back = "teach - taught - taught" });
        inglese.Cards.Add(new Card { Front = "to choose", Back = "choose - chose - chosen" });
        inglese.Cards.Add(new Card { Front = "to write", Back = "write - wrote - written" });
        inglese.Cards.Add(new Card { Front = "to fly", Back = "fly - flew - flown" });

        var info = new Deck { Name = "Reti", Materia = "Informatica", Descrizione = "TPSIT - modello ISO/OSI e TCP/IP" };
        info.Cards.Add(new Card { Front = "Quanti livelli ha il modello ISO/OSI?", Back = "7" });
        info.Cards.Add(new Card { Front = "A che livello lavora il protocollo IP?", Back = "Livello 3 - Rete" });
        info.Cards.Add(new Card { Front = "Porta di default di HTTPS", Back = "443" });
        info.Cards.Add(new Card { Front = "Cosa fa il DNS?", Back = "Traduce i nomi di dominio in indirizzi IP" });

        var filosofia = new Deck { Name = "Filosofia", Materia = "Filosofia", Descrizione = "Autori e concetti fondamentali" };
        filosofia.Cards.Add(new Card { Front = "Chi è il filosofo della maieutica?", Back = "Socrate" });
        filosofia.Cards.Add(new Card { Front = "Dove si trovano le idee secondo Platone?", Back = "In un mondo separato e superiore, il mondo intelligibile" });
        filosofia.Cards.Add(new Card { Front = "Per Aristotele, qual è il fine ultimo dell'uomo?", Back = "La felicità (eudaimonia), raggiunta con la virtù" });
        filosofia.Cards.Add(new Card { Front = "Qual è il fondamento della filosofia di Cartesio?", Back = "Il cogito: «Penso, dunque sono»" });
        filosofia.Cards.Add(new Card { Front = "Che cosa indaga la Critica della ragion pura di Kant?", Back = "I limiti e le condizioni della conoscenza umana" });
        filosofia.Cards.Add(new Card { Front = "Chi ha scritto «Così parlò Zarathustra»?", Back = "Friedrich Nietzsche" });
        filosofia.Cards.Add(new Card { Front = "Che cos'è la «banalità del male» per Hannah Arendt?", Back = "Il male compiuto senza pensiero critico da persone comuni" });

        var pinback = new Deck { Name = "Pinback", Materia = "Musica", Descrizione = "Indie rock da San Diego" };
        pinback.Cards.Add(new Card { Front = "In che città e in che anno si sono formati i Pinback?", Back = "San Diego, 1998" });
        pinback.Cards.Add(new Card { Front = "Chi sono i due membri fondatori dei Pinback?", Back = "Rob Crow e Armistead «Zach» Smith IV" });
        pinback.Cards.Add(new Card { Front = "Da dove viene il nome della band?", Back = "Dal personaggio del film Dark Star (1974)" });
        pinback.Cards.Add(new Card { Front = "Qual è l'album di debutto dei Pinback?", Back = "Pinback (1999)" });
        pinback.Cards.Add(new Card { Front = "Quale album del 2004 contiene «Fortress»?", Back = "Summer in Abaddon" });
        pinback.Cards.Add(new Card { Front = "Quale album del 2007 contiene «Good to Sea»?", Back = "Autumn of the Seraphs" });
        pinback.Cards.Add(new Card { Front = "Qual è l'ultimo album in studio dei Pinback?", Back = "Information Retrieved (2012)" });

        var muse = new Deck { Name = "Muse", Materia = "Musica", Descrizione = "Rock alternativo da Teignmouth" };
        muse.Cards.Add(new Card { Front = "In che città si sono formati i Muse?", Back = "Teignmouth, Devon (Inghilterra)" });
        muse.Cards.Add(new Card { Front = "Con quale nome vinsero il battle of the bands nel 1994?", Back = "Rocket Baby Dolls" });
        muse.Cards.Add(new Card { Front = "Chi compone la formazione dei Muse?", Back = "Matt Bellamy, Chris Wolstenholme e Dominic Howard" });
        muse.Cards.Add(new Card { Front = "Qual è l'album di debutto dei Muse?", Back = "Showbiz (1999)" });
        muse.Cards.Add(new Card { Front = "Quale album del 2006 contiene «Knights of Cydonia»?", Back = "Black Holes and Revelations" });
        muse.Cards.Add(new Card { Front = "Quale album del 2009 contiene «Uprising»?", Back = "The Resistance, vincitore del Grammy come miglior album rock" });
        muse.Cards.Add(new Card { Front = "Quale album del 2015 è prodotto da Mutt Lange?", Back = "Drones" });
        muse.Cards.Add(new Card { Front = "Qual è l'ultimo album in studio dei Muse?", Back = "Will of the People (2022)" });

        var stp = new Deck { Name = "Stone Temple Pilots", Materia = "Musica", Descrizione = "Grunge e rock alternativo da San Diego" };
        stp.Cards.Add(new Card { Front = "In che città e in che anno si sono formati gli STP?", Back = "San Diego, 1989" });
        stp.Cards.Add(new Card { Front = "Chi era la formazione originale?", Back = "Scott Weiland, Dean DeLeo, Robert DeLeo ed Eric Kretz" });
        stp.Cards.Add(new Card { Front = "Qual era il nome della band prima di Stone Temple Pilots?", Back = "Mighty Joe Young (e ancora prima Swing)" });
        stp.Cards.Add(new Card { Front = "Da dove viene l'abbreviazione STP?", Back = "Dagli adesivi della STP Motor Oil" });
        stp.Cards.Add(new Card { Front = "Qual è l'album di debutto degli STP?", Back = "Core (1992)" });
        stp.Cards.Add(new Card { Front = "Chi ha prodotto i primi cinque album?", Back = "Brendan O'Brien" });
        stp.Cards.Add(new Card { Front = "Quale album del 1994 debuttò al numero 1?", Back = "Purple" });
        stp.Cards.Add(new Card { Front = "Quale album del 1996 contiene «Big Bang Baby»?", Back = "Tiny Music... Songs from the Vatican Gift Shop" });
        stp.Cards.Add(new Card { Front = "Chi ha cantato negli STP dal 2013 al 2015?", Back = "Chester Bennington, nell'EP High Rise" });
        stp.Cards.Add(new Card { Front = "Chi è il cantante dal 2017 e che album ha inciso?", Back = "Jeff Gutt, nel secondo album omonimo (2018)" });
        stp.Cards.Add(new Card { Front = "Che cos'è Perdida (2020)?", Back = "L'ottavo album, interamente acustico" });

        db.Decks.AddRange(storia, scienze, inglese, info, filosofia, pinback, muse, stp);
        db.SaveChanges();

        // Seed quiz questions (correct answer index is zero-based)
        db.Questions.AddRange(
            new QuizQuestion { DeckId = storia.Id, Domanda = "In che anno è stata proclamata l'Unità d'Italia?", Opzioni = "1848|1861|1870|1915", RispostaCorretta = 1, Spiegazione = "Il 17 marzo 1861 a Torino." },
            new QuizQuestion { DeckId = storia.Id, Domanda = "Chi guidò la spedizione dei Mille?", Opzioni = "Cavour|Mazzini|Garibaldi|Vittorio Emanuele II", RispostaCorretta = 2 },
            new QuizQuestion { DeckId = storia.Id, Domanda = "Da dove partì la spedizione dei Mille?", Opzioni = "Quarto (Genova)|Marsala|Napoli|Livorno", RispostaCorretta = 0, Spiegazione = "Partì da Quarto e sbarcò a Marsala." },
            new QuizQuestion { DeckId = storia.Id, Domanda = "Quale città fu la prima capitale del Regno d'Italia?", Opzioni = "Roma|Firenze|Torino|Milano", RispostaCorretta = 2 },
            new QuizQuestion { DeckId = storia.Id, Domanda = "Con quale evento Roma entra nel Regno d'Italia?", Opzioni = "Breccia di Porta Pia|Battaglia di Solferino|Plebiscito di Napoli|Congresso di Vienna", RispostaCorretta = 0 },
            new QuizQuestion { DeckId = scienze.Id, Domanda = "Quale organulo produce energia (ATP)?", Opzioni = "Ribosoma|Mitocondrio|Lisosoma|Vacuolo", RispostaCorretta = 1 },
            new QuizQuestion { DeckId = scienze.Id, Domanda = "Quale di queste cellule NON ha il nucleo?", Opzioni = "Neurone|Batterio|Cellula vegetale|Globulo bianco", RispostaCorretta = 1, Spiegazione = "I batteri sono procarioti." },
            new QuizQuestion { DeckId = scienze.Id, Domanda = "Dove avviene la fotosintesi?", Opzioni = "Nel nucleo|Nei mitocondri|Nei cloroplasti|Nella membrana", RispostaCorretta = 2 },
            new QuizQuestion { DeckId = scienze.Id, Domanda = "Cosa fanno i ribosomi?", Opzioni = "Sintetizzano proteine|Digeriscono sostanze|Producono energia|Contengono il DNA", RispostaCorretta = 0 },
            new QuizQuestion { DeckId = info.Id, Domanda = "Quanti livelli ha il modello ISO/OSI?", Opzioni = "4|5|7|8", RispostaCorretta = 2 },
            new QuizQuestion { DeckId = info.Id, Domanda = "Quale protocollo traduce i nomi in indirizzi IP?", Opzioni = "HTTP|DNS|FTP|SMTP", RispostaCorretta = 1 },
            new QuizQuestion { DeckId = info.Id, Domanda = "Qual è la porta di default di HTTP?", Opzioni = "21|80|443|8080", RispostaCorretta = 1 },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Che cos'è la maieutica?", Opzioni = "L'arte di aiutare l'altro a far emergere la verità|L'arte di convincere con la retorica|Lo studio dei fenomeni naturali|La ricerca del piacere come fine", RispostaCorretta = 0, Spiegazione = "Socrate non trasmetteva dottrine: con le domande aiutava l'interlocutore a partorire la verità." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Secondo Platone, le cose sensibili sono...", Opzioni = "Copie imperfette delle idee|La vera e unica realtà|Creazioni della mente umana|Sostanze prive di forma", RispostaCorretta = 0, Spiegazione = "Nel mito della caverna le cose del mondo sensibile sono ombre delle idee." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Per Aristotele, in che cosa consiste la virtù?", Opzioni = "Nel giusto mezzo tra due estremi|Nella rinuncia a ogni piacere|Nel dominio sugli altri|Nella contemplazione delle idee separate", RispostaCorretta = 0, Spiegazione = "La virtù è il giusto mezzo tra vizi opposti, scelto con prudenza." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "«Penso, dunque sono» è il punto di partenza di quale filosofo?", Opzioni = "Cartesio|Hume|Kant|Hegel", RispostaCorretta = 0, Spiegazione = "Cartesio dubita di tutto e trova nel pensiero l'unica certezza." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Secondo Kant, da che cosa nasce la conoscenza?", Opzioni = "Dalla sola ragione|Dalla sola esperienza|Dalla sintesi di esperienza e categorie dell'intelletto|Dall'illuminazione divina", RispostaCorretta = 2, Spiegazione = "La conoscenza nasce dall'incontro tra i dati dei sensi e le forme a priori dell'intelletto." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Chi ha scritto «Così parlò Zarathustra»?", Opzioni = "Hegel|Nietzsche|Kierkegaard|Schopenhauer", RispostaCorretta = 1, Spiegazione = "Nietzsche affida a Zarathustra l'annuncio dell'oltreuomo." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Perché per Sartre l'uomo è «condannato a essere libero»?", Opzioni = "Perché è obbligato a scegliere e a dare senso alla propria esistenza|Perché non può controllare le proprie azioni|Perché la libertà è un dono divino|Perché la società gli impone le regole", RispostaCorretta = 0, Spiegazione = "Per Sartre l'esistenza precede l'essenza: l'uomo è libero e responsabile delle sue scelte." },
            new QuizQuestion { DeckId = filosofia.Id, Domanda = "Chi ha scritto «Il capitale»?", Opzioni = "Adam Smith|Karl Marx|Max Weber|John Stuart Mill", RispostaCorretta = 1, Spiegazione = "Marx analizza lo sfruttamento e il conflitto tra borghesia e proletariato." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "In quale città si sono formati i Pinback?", Opzioni = "Portland|San Diego|Seattle|Chicago", RispostaCorretta = 1, Spiegazione = "La band nasce a San Diego, in California, nel 1998." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "Da quale film del 1974 prende il nome la band?", Opzioni = "Alien|Blade Runner|Dark Star|2001: Odissea nello spazio", RispostaCorretta = 2, Spiegazione = "«Pinback» è un personaggio di Dark Star, interpretato da Dan O'Bannon." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "Chi sono i due membri fondatori dei Pinback?", Opzioni = "Rob Crow e Chris Prescott|Rob Crow e Armistead Burwell Smith IV|Armistead Burwell Smith IV e Tom Zinser|Rob Crow e Mario Rubalcaba", RispostaCorretta = 1, Spiegazione = "Rob Crow e Armistead «Zach» Smith IV sono gli unici membri presenti in tutta la storia della band." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "In che anno è uscito l'album di debutto omonimo?", Opzioni = "1996|1998|1999|2001", RispostaCorretta = 2, Spiegazione = "«Pinback» è uscito il 12 ottobre 1999 per Ace Fu Records." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "In quale album si trova «Penelope»?", Opzioni = "Pinback|Blue Screen Life|Summer in Abaddon|Autumn of the Seraphs", RispostaCorretta = 1, Spiegazione = "«Penelope» è la quinta traccia di Blue Screen Life (2001)." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "In quale album si trova «Fortress»?", Opzioni = "Blue Screen Life|Information Retrieved|Summer in Abaddon|Autumn of the Seraphs", RispostaCorretta = 2, Spiegazione = "«Fortress» è la quinta traccia di Summer in Abaddon (2004)." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "In quale album si trova «Good to Sea»?", Opzioni = "Autumn of the Seraphs|Summer in Abaddon|Blue Screen Life|Information Retrieved", RispostaCorretta = 0, Spiegazione = "«Good to Sea» è la terza traccia di Autumn of the Seraphs (2007)." },
            new QuizQuestion { DeckId = pinback.Id, Domanda = "Chi è il batterista stabile della band dal 2005?", Opzioni = "Tom Zinser|Mario Rubalcaba|Chris Prescott|Zach Smith", RispostaCorretta = 2, Spiegazione = "Chris Prescott è il batterista della band dal 2005." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "In quale città si sono formati i Muse?", Opzioni = "Londra|Teignmouth|Manchester|Bristol", RispostaCorretta = 1, Spiegazione = "Il trio nasce a Teignmouth, in Devon, nel 1994." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "In che anno si sono formati i Muse?", Opzioni = "1990|1994|1998|2001", RispostaCorretta = 1, Spiegazione = "La band si forma nel 1994, quando i membri erano ancora a scuola." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "Con quale nome vinsero il battle of the bands nel 1994?", Opzioni = "Rocket Baby Dolls|Gothic Plague|Fixed Penalty|Carnage Mayhem", RispostaCorretta = 0, Spiegazione = "Dopo quella vittoria cambiarono nome in Muse e iniziarono a fare sul serio." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "Chi compone la formazione dei Muse?", Opzioni = "Matt Bellamy, Chris Wolstenholme e Dominic Howard|Matt Bellamy, Dominic Howard e Morgan Nicholls|Chris Wolstenholme, Tom Kirk e Dominic Howard|Matt Bellamy, Chris Wolstenholme e Dan Lancaster", RispostaCorretta = 0, Spiegazione = "Bellamy (voce, chitarra), Wolstenholme (basso) e Howard (batteria) sono i tre membri ufficiali." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "Qual è l'album di debutto dei Muse?", Opzioni = "Showbiz|Origin of Symmetry|Absolution|Black Holes and Revelations", RispostaCorretta = 0, Spiegazione = "«Showbiz» è uscito nel 1999." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "In quale album si trova «Knights of Cydonia»?", Opzioni = "Absolution|Black Holes and Revelations|The Resistance|Drones", RispostaCorretta = 1, Spiegazione = "È l'ultima traccia di Black Holes and Revelations (2006)." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "In quale album si trova «Uprising»?", Opzioni = "The 2nd Law|Drones|The Resistance|Simulation Theory", RispostaCorretta = 2, Spiegazione = "«Uprising» apre The Resistance (2009), che vinse il Grammy come miglior album rock." },
            new QuizQuestion { DeckId = muse.Id, Domanda = "Chi ha prodotto «Drones» insieme ai Muse?", Opzioni = "Rick Rubin|Mutt Lange|Rich Costey|Steve Lillywhite", RispostaCorretta = 1, Spiegazione = "Drones (2015) è stato prodotto da Mutt Lange e dai Muse." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "In quale città si sono formati gli Stone Temple Pilots?", Opzioni = "Los Angeles|San Diego|Seattle|Sacramento", RispostaCorretta = 1, Spiegazione = "Il gruppo nasce a San Diego, in California, nel 1989." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Quale nome dovettero abbandonare perché apparteneva già a un bluesman?", Opzioni = "Swing|Mighty Joe Young|Talk Show|Army of Anyone", RispostaCorretta = 1, Spiegazione = "Il loro avvocato li avvisò che esisteva già il bluesman Mighty Joe Young." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Chi faceva parte della formazione originale?", Opzioni = "Scott Weiland, Dean DeLeo, Robert DeLeo ed Eric Kretz|Scott Weiland, Chester Bennington, Dean DeLeo ed Eric Kretz|Scott Weiland, Dave Coutts, Robert DeLeo ed Eric Kretz|Scott Weiland, Jeff Gutt, Dean DeLeo ed Eric Kretz", RispostaCorretta = 0, Spiegazione = "Weiland alla voce, i fratelli Dean e Robert DeLeo a chitarra e basso, Eric Kretz alla batteria." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Da dove viene l'abbreviazione STP?", Opzioni = "Dagli adesivi della STP Motor Oil|Dalle iniziali dei quattro membri|Dal nome di un tempio di San Diego|Da un film di fantascienza", RispostaCorretta = 0, Spiegazione = "I membri erano fan da ragazzi degli adesivi della STP Motor Oil: da lì l'idea delle iniziali." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Qual è l'album di debutto degli STP?", Opzioni = "Purple|Core|Tiny Music... Songs from the Vatican Gift Shop|No. 4", RispostaCorretta = 1, Spiegazione = "«Core» è uscito il 29 settembre 1992 e arrivò al numero 3 della Billboard 200." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Chi ha prodotto i primi cinque album della band?", Opzioni = "Rick Rubin|Butch Vig|Brendan O'Brien|Steve Albini", RispostaCorretta = 2, Spiegazione = "Brendan O'Brien ha prodotto da «Core» fino a «Shangri-La Dee Da»." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Per quale brano vinsero il Grammy come Best Hard Rock Performance nel 1994?", Opzioni = "Sex Type Thing|Creep|Plush|Wicked Garden", RispostaCorretta = 2, Spiegazione = "«Plush» vinse il Grammy nel marzo 1994, nella 36ª edizione dei premi." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Quale album debuttò al numero 1 della Billboard 200?", Opzioni = "Core|Purple|Tiny Music... Songs from the Vatican Gift Shop|No. 4", RispostaCorretta = 1, Spiegazione = "«Purple» (1994) restò in vetta per tre settimane: è l'unico album della band arrivato al numero 1." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Per quante settimane «Interstate Love Song» restò in cima alla classifica album rock?", Opzioni = "5|10|15|20", RispostaCorretta = 2, Spiegazione = "Quindici settimane consecutive: all'epoca fu un record." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "In quale film del 1994 compare «Big Empty»?", Opzioni = "Pulp Fiction|Il corvo (The Crow)|Reality Bites|Natural Born Killers", RispostaCorretta = 1, Spiegazione = "Il brano fu inciso nel 1993 per la colonna sonora di «The Crow» e poi inserito in «Purple»." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Quale brano strumentale apre «Tiny Music...»?", Opzioni = "Press Play|And So I Know|Adhesive|Ride the Cliché", RispostaCorretta = 0, Spiegazione = "«Press Play» dura 81 secondi ed è suonato con il piano Rhodes." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "In quale album si trova «Sour Girl»?", Opzioni = "Tiny Music... Songs from the Vatican Gift Shop|No. 4|Shangri-La Dee Da|Stone Temple Pilots (2010)", RispostaCorretta = 1, Spiegazione = "«Sour Girl» è la quinta traccia di «No. 4» (1999)." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "In quale album si trova «Days of the Week»?", Opzioni = "No. 4|Shangri-La Dee Da|Stone Temple Pilots (2010)|Perdida", RispostaCorretta = 1, Spiegazione = "È il primo singolo di «Shangri-La Dee Da» (2001), registrato in una villa a Malibu." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Come si chiama l'EP del 2013 inciso con Chester Bennington?", Opzioni = "High Rise|Thank You|Perdida|No. 4", RispostaCorretta = 0, Spiegazione = "«High Rise» contiene cinque brani ed è l'unica pubblicazione con Bennington alla voce." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Chi è il cantante del secondo album omonimo, uscito nel 2018?", Opzioni = "Jeff Gutt|Chester Bennington|Dave Coutts|Richard Patrick", RispostaCorretta = 0, Spiegazione = "Jeff Gutt è stato scelto con un'audizione online e annunciato nel novembre 2017." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Che tipo di album è «Perdida» (2020)?", Opzioni = "Un album dal vivo|Un album acustico|Un EP di cinque brani|Una raccolta di greatest hits", RispostaCorretta = 1, Spiegazione = "È l'ottavo album in studio, interamente acustico e registrato con strumenti d'epoca." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "In quale supergruppo entrò Scott Weiland dopo lo scioglimento del 2003?", Opzioni = "Audioslave|Velvet Revolver|Army of Anyone|Mad Season", RispostaCorretta = 1, Spiegazione = "Con Slash e Duff McKagan incise «Contraband» (2004) e «Libertad» (2007)." },
            new QuizQuestion { DeckId = stp.Id, Domanda = "Con chi formarono gli Army of Anyone i fratelli DeLeo?", Opzioni = "Richard Patrick|Chris Cornell|Layne Staley|Dave Grohl", RispostaCorretta = 0, Spiegazione = "Con il cantante dei Filter Richard Patrick e il batterista Ray Luzier, nel 2006." }
        );
        db.SaveChanges();
    }
}
