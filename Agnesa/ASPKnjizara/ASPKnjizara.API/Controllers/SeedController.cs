using ASPKnjizara.DataAccess;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeedController : ControllerBase
    {
        private readonly ASPContext context;

        public SeedController(ASPContext ctx)
        {
            context = ctx;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                if (context.Books.Any())
                {
                    return BadRequest("Podaci vec postoje u bazi");
                }

                var useCases = new List<UseCase>
                {
                    
                    new UseCase { Id = "register-user",        Name = "Register User" },
                    new UseCase { Id = "search-books",         Name = "Search Books" },
                    new UseCase { Id = "get-book",             Name = "Get Single Book" },
                    new UseCase { Id = "get-discount-names",   Name = "Get Discount Names" },
                    new UseCase { Id = "get-discounts",        Name = "Get Discounts" },
                    new UseCase { Id = "get-categories",       Name = "Get Categories" },
                    new UseCase { Id = "get-single-author",    Name = "Get Single Author" },
                    new UseCase { Id = "get-authors",          Name = "Get Authors" },
                    new UseCase { Id = "get-statuses",         Name = "Get Statuses" },
                    new UseCase { Id = "search-publishers",    Name = "Search Publishers" },
                    new UseCase { Id = "create-rating",        Name = "Create Rating" },
                    new UseCase { Id = "get-book-ratings",     Name = "Get Book Ratings" },
                    new UseCase { Id = "get-cart",             Name = "Get Cart" },
                    new UseCase { Id = "add-to-cart",          Name = "Add to Cart" },
                    new UseCase { Id = "remove-from-cart",     Name = "Remove from Cart" },
                    new UseCase { Id = "clear-cart",           Name = "Clear Cart" },
                    new UseCase { Id = "update-cart-quantity", Name = "Update Cart Quantity" },
                    new UseCase { Id = "create-order",         Name = "Create Order" },
                    new UseCase { Id = "search-cities",        Name = "Search Cities" },
                    new UseCase { Id = "get-users",            Name = "Get Users" },
                    new UseCase { Id = "get-orders",           Name = "Get Orders" },
                    new UseCase { Id = "get-auditlog",         Name = "Get Audit Log" },
                    new UseCase { Id = "insert-category",      Name = "Insert Category" },
                    new UseCase { Id = "insert-city",          Name = "Insert City" },
                    new UseCase { Id = "insert-discount-name", Name = "Insert Discount Name" },
                    new UseCase { Id = "insert-publisher",     Name = "Insert Publisher" },
                    new UseCase { Id = "create-book",          Name = "Create Book" },
                    new UseCase { Id = "edit-book",            Name = "Edit Book" },
                    new UseCase { Id = "delete-book",          Name = "Delete Book" },
                    new UseCase { Id = "create-author",        Name = "Create Author" },
                    new UseCase { Id = "edit-author",          Name = "Edit Author" },
                    new UseCase { Id = "delete-author",        Name = "Delete Author" },
                    new UseCase { Id = "create-discount",      Name = "Create Discount" },
                    new UseCase { Id = "edit-order",           Name = "Edit Order" },
                    new UseCase { Id = "get-current-user",     Name = "Get Current User" },
                    new UseCase { Id = "get-my-orders",        Name = "Get My Orders" },
                    new UseCase { Id = "edit-category",        Name = "Edit Category" },
                    new UseCase { Id = "delete-category",      Name = "Delete Category" },
                    new UseCase { Id = "get-category-by-id",   Name = "Get Category By Id" },
                    new UseCase { Id = "edit-publisher",       Name = "Edit Publisher" },
                    new UseCase { Id = "delete-publisher",     Name = "Delete Publisher" },
                    new UseCase { Id = "get-publisher-by-id",  Name = "Get Publisher By Id" },
                    new UseCase { Id = "edit-discount",        Name = "Edit Discount" },
                    new UseCase { Id = "delete-discount",      Name = "Delete Discount" },
                    new UseCase { Id = "get-discount-by-id",   Name = "Get Discount By Id" },
                    new UseCase { Id = "delete-auditlog",      Name = "Delete Audit Log" },
                };

                var userUseCaseIds = new HashSet<string>
                {
                    "register-user", "search-books", "get-book", "get-discount-names",
                    "get-discounts", "get-categories", "get-single-author", "get-authors",
                    "get-statuses", "search-publishers", "create-rating",
                    "get-cart", "add-to-cart", "remove-from-cart", "clear-cart",
                    "update-cart-quantity", "create-order", "get-book-ratings",
                    "get-current-user", "get-my-orders",
                };

                var roleUser = new Role
                {
                    Name = "User",
                    RoleUseCases = userUseCaseIds
                        .Select(x => new RoleUseCase { UseCaseId = x })
                        .ToHashSet()
                };

                var roleAdmin = new Role
                {
                    Name = "Admin",
                    RoleUseCases = useCases
                        .Select(x => new RoleUseCase { UseCaseId = x.Id })
                        .ToHashSet()
                };

              
                var categories = new List<Category>
                {
                    new Category { Name = "Roman" },
                    new Category { Name = "Klasična literatura" },
                    new Category { Name = "Naučna fantastika" },
                    new Category { Name = "Poezija" },
                    new Category { Name = "Filozofija" },
                    new Category { Name = "Dečije knjige" }
                };

                var authors = new List<Autor>
                {
                    new Autor
                    {
                        FirstName = "Fjodor",
                        LastName = "Dostojevski",
                        BirthYear = 1821,
                        DeathYear = 1881,
                        Nationality = "Ruska",
                        Biography = "Fjodor Mihajlovič Dostojevski (1821–1881) jedan je od najvećih i najuticajnijih pisaca u istoriji svetske književnosti. Rođen u Moskvi, u porodici lekara, odrastao je u relativnom siromaštvu i od rane mladosti bio izložen surovosti ruskog društva. Studirao je vojnu inženjeriju u Sankt Peterburgu, ali ga je srce vuklo ka književnosti. Svoj prvi roman, 'Jadni ljudi' (1846), objavio je u dvadeset četvrtoj godini i odmah privukao pažnju kritičara.\n\nUbrzo potom usledio je životni preokret koji je zauvek oblikovao njegovo stvaralaštvo. Godine 1849. uhapšen je zbog učešća u revolucionarnom krugu Petraševaca i osuđen na smrt. Na gubilištu, u poslednjim sekundama, kazna mu je preinačena u četiri godine robije u Sibiru, a potom još četiri godine vojničke službe. To iskustvo suočavanja sa smrću i život među osuđenicima opisao je u 'Zapiskima iz mrtvog doma' (1862) jednom od najsnažnijih autobiografskih dela u literaturi.\n\nPo povratku u književni život, Dostojevski je stvorio niz romana koji su preokrenuli razumevanje psihologije u fikciji. 'Zločin i kazna' (1866), 'Idiot' (1869), 'Demoni' (1872) i 'Braća Karamazovi' (1880) istražuju pitanja krivice, slobode, vere, nihilizma i ljudske prirode s dubinom i intenzitetom koji ni pre ni posle njega nije dostignut. Bio je preteča egzistencijalizma i jedan od omiljenih pisaca Frojda, Ničea i Ajnštajna. Umro je u Sankt Peterburgu 1881. godine, samo tri meseca po objavljivanju 'Braće Karamazovi'.",
                        Image = "fjodordostojevski.jpg"
                    },
                    new Autor
                    {
                        FirstName = "Lav",
                        LastName = "Tolstoj",
                        BirthYear = 1828,
                        DeathYear = 1910,
                        Nationality = "Ruska",
                        Biography = "Lav Nikolajevič Tolstoj (1828–1910) smatra se jednim od dva najveća romanopisca u istoriji (uz Dostojevskog), a mnogi kritičari ga smatraju najvećim prozaistom svih vremena. Rođen na porodičnom imanju Jasna Poljana u Tuli, Rusija, odrastao je u aristokratskoj porodici. Studije na Kazanjskom univerzitetu napustio je pre završetka, a potom je proveo nekoliko godina lutajući i eksperimentišući s načinom života pre nego što se posvetio pisanju.\n\nSvoja prva dela 'Detinjstvo' (1852), 'Dečaštvo' (1854) i 'Mladost' (1856) objavio je dok je još služio u vojsci kao artiljerijski oficir na Kavkazu i u Krimskom ratu. Iskustvo rata duboko ga je potreslo i ostavilo trag u kratkim pričama o Sevastopolju. Međutim, svetsku slavu doneli su mu epski romani 'Rat i mir' (1869) i 'Ana Karenjina' (1878), koji i danas važe za remek-dela ne samo ruske, već i ukupne svetske književnosti.\n\nU kasnijim godinama Tolstoj je doživeo duhovnu krizu i radikalno promenio pogled na život. Odrekao se prethodnih romana, razvio sopstvenu hrišćansku filozofiju zasnovanu na nenasilju, asketizmu i racionalnom tumačenju Hristovog učenja, čime je uticao na Mahatmu Gandija. Napisao je i filozofski testament 'Šta je umetnost?' (1897) u kom je odbacio skoro sve što je prethodno stvorio. Umro je 1910. na jednoj od ruskih železničkih stanica, pokušavajući da pobegne od sopstvene slave i nasledstva.",
                        Image = "lavtolstoj.jpg"
                    },
                    new Autor
                    {
                        FirstName = "Džejn",
                        LastName = "Ostin",
                        BirthYear = 1775,
                        DeathYear = 1817,
                        Nationality = "Britanska",
                        Biography = "Džejn Ostin (1775–1817) jedna je od najomiljenijih i najviše čitanih engleskih pisaca svih vremena, čija dela i danas privlače milione čitalaca širom sveta. Rođena u malom seoskom mestu Stiventon u Hampširu, Engleska, kao sedmo od osmoro dece sveštenika Džordža Ostina, nikada se nije udala niti napustila roditeljski dom. Svakodnevni život engleske provincije bio je sve što joj je trebalo za stvaranje neprolaznih likova.\n\nOstin je počela pisati kao tinejdžerka, parodirajući sentimentalne romane koji su bili u modi. Prvu verziju 'Gordosti i predrasude' tada nazvanu 'Prve utiske' završila je sa samo dvadeset i jednom godinom, ali roman je objavljen tek 1813. U međuvremenu je napisala i prvu verziju 'Razuma i osećajnosti' (objavljeno 1811), koja je bila prvi roman objavljen pod njenim imenom iako anonimno, jer su žene pisci u to vreme retko objavljivale pod sopstvenim imenom.\n\nNjenoj ostavštini pripada šest romana: 'Razum i osećajnost', 'Gordost i predrasuda', 'Mensfild park', 'Ema', 'Northanger Abbey' i posthumno objavljeni 'Ubeđivanje'. Svi se bave temama ljubavi, braka i društvenih konvencija Ređentske ere, prikazanim kroz preciznu, ironičnu i duhovitu prozu. Njen stil je jasan, suptilan i lako prepoznatljiv. Umrla je 1817. u Vinčesteru, sa svega 41 godinom, a razlog njene bolesti i danas nije do kraja razjašnjen.",
                        Image = "džejnostin.jpg"
                    },
                    new Autor
                    {
                        FirstName = "Čarls",
                        LastName = "Dikens",
                        BirthYear = 1812,
                        DeathYear = 1870,
                        Nationality = "Britanska",
                        Biography = "Čarls Džon Hafam Dikens (1812–1870) najpoznatiji je britanski pisac viktorijanskog doba i jedan od najpopularnijih romanopisaca svih vremena. Rođen u Portsmautu, odrastao je u siromaštvu otac mu je bio zatvoren zbog dugova, a on je sa dvanaest godina radio u fabrici paste za cipele. Ovo iskustvo poniženja i socijalne nepravde duboko ga je obeležilo i postalo centralna tema gotovo svih njegovih dela.\n\nDikens je karijeru gradio polako, počevši kao novinski izveštač, a zatim objavljujući u nastavcima humorističke skice koje su se ubrzo pretvorile u popularne romane. 'Pikvikovci' (1836–37) doneli su mu slavu, a potom je sledila neprekinuta serija bestselera: 'Oliver Tvist' (1838), 'Nikolas Naklbi' (1839), 'Stara radoznalica' (1841), 'Barnabi Radž' (1841), 'Martin Čazlvit' (1844), 'Dombej i sin' (1848), 'Dejvid Koperfild' (1850), 'Bleak House' (1853), 'Teška vremena' (1854), 'Mali Dorit' (1857), 'Priča o dva grada' (1859), 'Velika očekivanja' (1861) i 'Naš zajednički prijatelj' (1865).\n\nDikens je bio ne samo pisac već i socijalni reformator. Kroz svoja dela žestoko je kritikovao radne domove, dečiji rad, loše zatvore i nehumano obrazovanje. Imao je neverovatnu sposobnost stvaranja upečatljivih likova od mračnih zlikovaca do simpatičnih ekscentrika koji su postali deo kolektivnog kulturnog pamćenja. Umro je 1870. od moždanog udara, ne završivši roman 'Misteriozni slučaj Edvina Druda'.",
                        Image = "carlsdikens.jpg"
                    },
                    new Autor
                    {
                        FirstName = "Onore de",
                        LastName = "Balzak",
                        BirthYear = 1799,
                        DeathYear = 1850,
                        Nationality = "Francuska",
                        Biography = "Onore de Balzak (1799–1850) jedan je od osnivača evropskog realizma i autor jednog od najambicioznijih književnih projekata u istoriji ciklusa romana i priča pod zajedničkim naslovom 'Ljudska komedija' (La Comédie humaine). Taj ciklus, koji obuhvata oko devedeset romana, novela i kratkih priča, zamišljen je kao sveobuhvatna panorama francuskog društva od Revolucije do 1840-ih sa više od dve hiljade likova koji se pojavljuju i nestaju kroz različita dela.\n\nRođen u Turu, Balzak je studirao pravo ali se brzo okrenuo književnosti. Pre nego što je pronašao pravi glas, pisao je pod pseudonimima jeftine avanturističke romane, a uz to se upuštao u razne biznis poduhvate koji su ga ostavljali u dugovima. Dugovi su zapravo bili konstantan motiv njegova života gotovo nikada nije imao novca, a istovremeno je živeo rasipnički i trošio neumereno. Da bi otplatio dugove, pisao je neverovatnom brzinom, ponekad i po šesnaest sati dnevno, podstičan ogromnim količinama kafe.\n\nNjegova najznačajnija dela uključuju 'Otac Gorijot' (1835), 'Eugeniu Grandet' (1833), 'Izgubljene iluzije' (1837–43) i 'Sjaj i beda kurtizana' (1847). Balzak je bio jedan od prvih pisaca koji je sustavno opisivao novac, ambiciju i klasnu borbu kao pokretačke sile modernog društva. Umro je 1850. godine od zastoja srca, iscrpljen godinama rada.",
                        Image = "onoredebalzak.jpg"
                    },
                    new Autor
                    {
                        FirstName = "Marko",
                        LastName = "Aurelije",
                        BirthYear = 121,
                        DeathYear = 180,
                        Nationality = "Rimska",
                        Biography = "Marko Aurelije Antonin (121–180) bio je rimski car od 161. do 180. godine i jedan od najistaknutijih predstavnika stoičke filozofije. Često nazivan 'filozofom na prestolu', predstavlja retki primer vladara koji je istinski živeo prema filozofskim načelima koja je zastupao. Vladao je u periodu kada je Rimsko carstvo bilo na vrhuncu moći, ali i pod stalnim pritiscima od graničnih ratova do kuge koja je poharala imperiju.\n\nNjegovo filozofsko delo 'Razgovori sa sobom' (Meditationes) nije nastalo s namerom objavljivanja to su lični zapisi, vođeni na grčkom jeziku, u kojima car vodi intimni razgovor sa sopstvenim unutrašnjim glasom. Pisano tokom vojnih kampanja na Dunavu, ovo delo predstavlja dnevnik neprekidnih nastojanja da se ostane dobar, razuman i miran usred haosa vlasti i rata. Kroz kratke fragmente Marko Aurelije se podstiče na strpljenje, poniznost, svesnost prolaznosti i privrženost dužnosti.\n\nStoicizam koji je zastupao počiva na uverenju da jedino naše misli i stavovi jesu u našoj moći, a ne spoljna dešavanja. Ovo učenje, izraženo u 'Razgovorima sa sobom', danas je popularnije nego ikad stoicizam je doživeo renesansu kao filozofski i praktični okvir za suočavanje sa stresom, nesigurnošću i gubitkom. Marko Aurelije umro je 180. godine u Vindoboni (današnji Beč), verovatno od kuge, dok je vodio vojnu kampanju.",
                        Image = "markoaurelije.jpg"
                    }
                };

                var publishers = new List<Publisher>
                {
                    new Publisher { Name = "Laguna" },
                    new Publisher { Name = "Vulkan izdalastvo" },
                    new Publisher { Name = "Delfi" },
                    new Publisher { Name = "Data status" }
                };

                var books = new List<Book>
                {
                    new Book
                    {
                        Name = "Zločin i kazna",
                        ArticleCode = "BK-001",
                        Description = "Psihološki roman o siromašnom študentu Raskolnikovu koji ubija zajemčicu i zatim ga muči krivnja. Jedno od najznačajnijih dela svetske literature.",
                        Isbn = "978-86-521-0234-1",
                        NumberOfPages = 576,
                        PublicationYear = 1866,
                        Category = categories[0],
                        Author = authors[0],
                        Publisher = publishers[0],
                        Image = "zlocinikazna.jpg",
                        Quantity = 10
                    },
                    new Book
                    {
                        Name = "Rat i mir",
                        ArticleCode = "BK-002",
                        Description = "Monumentalni roman koji prati sudbine nekoliko ruskih porodica tokom Napoleonskih ratova. Smatra se jednim od najvećih romana ikada napisanih.",
                        Isbn = "978-86-521-0567-0",
                        NumberOfPages = 1225,
                        PublicationYear = 1869,
                        Category = categories[1],
                        Author = authors[1],
                        Publisher = publishers[0],
                        Image = "ratimir.jpg",
                        Quantity = 8
                    },
                    new Book
                    {
                        Name = "Gordost i predrasuda",
                        ArticleCode = "BK-003",
                        Description = "Klasičan roman o Elizabeti Benet i njenoj turbulentnoj vezi sa ponošnim Misterom Darcyjem. Remek-delo engleske literature puno duhovitosti i društvenog opservovanja.",
                        Isbn = "978-86-1013-021-4",
                        NumberOfPages = 432,
                        PublicationYear = 1813,
                        Category = categories[0],
                        Author = authors[2],
                        Publisher = publishers[1],
                        Image = "gordostipredrasuda.jpg",
                        Quantity = 12
                    },
                    new Book
                    {
                        Name = "Velika očekivanja",
                        ArticleCode = "BK-004",
                        Description = "Bildungsroman o siromašnom siroti Pipu koji neočekivano nasledi bogatstvo i postaje džentlmen u viktorijanskoj Engleskoj. Istraživanje identiteta, društvene klase i ambicije.",
                        Isbn = "978-86-1013-045-0",
                        NumberOfPages = 544,
                        PublicationYear = 1861,
                        Category = categories[1],
                        Author = authors[3],
                        Publisher = publishers[1],
                        Image = "velikaocekivanja.webp",
                        Quantity = 15
                    },
                    new Book
                    {
                        Name = "Otac Gorijot",
                        ArticleCode = "BK-005",
                        Description = "Roman o ocu koji žrtvuje sve za svoje kćerke koje ga zatim odbace, i ambicinoznog mladića koji otkriva moralne kompromise pariske društva.",
                        Isbn = "978-86-519-1234-7",
                        NumberOfPages = 368,
                        PublicationYear = 1835,
                        Category = categories[0],
                        Author = authors[4],
                        Publisher = publishers[2],
                        Image = "oracgoriot.jpg",
                        Quantity = 7
                    },
                    new Book
                    {
                        Name = "Samom sebi",
                        ArticleCode = "BK-006",
                        Description = "Lični dnevnik stoičkog cara Marka Aurelija zbirka razmišljanja o vrlini, dužnosti i spokojnosti. Jedno od najuticajnijih filozofskih dela svih vremena.",
                        Isbn = "978-86-1013-312-3",
                        NumberOfPages = 254,
                        PublicationYear = 180,
                        Category = categories[4],
                        Author = authors[5],
                        Publisher = publishers[3],
                        Image = "samomsebi.jpg",
                        Quantity = 20
                    },
                    new Book
                    {
                        Name = "Idiot",
                        ArticleCode = "BK-007",
                        Description = "Roman o Knezu Miškinu, čoveku čiste duše i dobrote koji pokušava da opstane u pokvarenom rusko društvu.",
                        Isbn = "978-86-521-0235-8",
                        NumberOfPages = 640,
                        PublicationYear = 1869,
                        Category = categories[1],
                        Author = authors[0],
                        Publisher = publishers[0],
                        Image = "idiot.jpg",
                        Quantity = 9
                    },
                    new Book
                    {
                        Name = "Braća Karamazovi",
                        ArticleCode = "BK-008",
                        Description = "Poslednji i najveći roman Dostojevskog, priča o tri brata i ubistvu njihovog oca istražuje veru, sumnju i moral.",
                        Isbn = "978-86-521-0236-5",
                        NumberOfPages = 824,
                        PublicationYear = 1880,
                        Category = categories[1],
                        Author = authors[0],
                        Publisher = publishers[0],
                        Image = "bracakaramazovi.webp",
                        Quantity = 6
                    },
                    new Book
                    {
                        Name = "Ana Karenjina",
                        ArticleCode = "BK-009",
                        Description = "Tragična priča o ljubavi i društvenim konvencijama u carskoj Rusiji, jedan od najvećih romana ikada napisanih.",
                        Isbn = "978-86-521-0568-7",
                        NumberOfPages = 864,
                        PublicationYear = 1878,
                        Category = categories[0],
                        Author = authors[1],
                        Publisher = publishers[0],
                        Image = "anakarenjina.jpg",
                        Quantity = 11
                    },
                    new Book
                    {
                        Name = "Ema",
                        ArticleCode = "BK-010",
                        Description = "Roman o mladoj i naivnoj provodadžinci Emi Vudhaus i njenim pokušajima da uredi ljubavne živote drugih.",
                        Isbn = "978-86-1013-022-1",
                        NumberOfPages = 474,
                        PublicationYear = 1815,
                        Category = categories[0],
                        Author = authors[2],
                        Publisher = publishers[1],
                        Image = "ema.jpg",
                        Quantity = 14
                    },
                    new Book
                    {
                        Name = "Razum i osećajnost",
                        ArticleCode = "BK-011",
                        Description = "Priča o sestrama Elinor i Merijen Dešvud i njihovom traganju za ljubavlju u engleskom visokom društvu.",
                        Isbn = "978-86-1013-023-8",
                        NumberOfPages = 409,
                        PublicationYear = 1811,
                        Category = categories[0],
                        Author = authors[2],
                        Publisher = publishers[1],
                        Image = "razumiosecajnost.jpg",
                        Quantity = 13
                    },
                    new Book
                    {
                        Name = "Oliver Tvist",
                        ArticleCode = "BK-012",
                        Description = "Priča o siročetu koje beži iz radnog doma i upada u svet londonskog podzemlja punog kriminala.",
                        Isbn = "978-86-1013-046-7",
                        NumberOfPages = 512,
                        PublicationYear = 1838,
                        Category = categories[1],
                        Author = authors[3],
                        Publisher = publishers[1],
                        Image = "olivertvist.webp",
                        Quantity = 10
                    },
                    new Book
                    {
                        Name = "Dejvid Koperfild",
                        ArticleCode = "BK-013",
                        Description = "Polu-autobiografski roman koji prati život Dejvida Koperfilda od detinjstva do zrelosti u viktorijanskoj Engleskoj.",
                        Isbn = "978-86-1013-047-4",
                        NumberOfPages = 768,
                        PublicationYear = 1850,
                        Category = categories[1],
                        Author = authors[3],
                        Publisher = publishers[2],
                        Image = "dejvidhoperfild.jpg",
                        Quantity = 8
                    },
                    new Book
                    {
                        Name = "Priča o dva grada",
                        ArticleCode = "BK-014",
                        Description = "Roman smešten u London i Pariz tokom Francuske revolucije, priča o žrtvi, osveti i vaskrsnuću.",
                        Isbn = "978-86-1013-048-1",
                        NumberOfPages = 448,
                        PublicationYear = 1859,
                        Category = categories[1],
                        Author = authors[3],
                        Publisher = publishers[2],
                        Image = "pricaodvagrada.jpg",
                        Quantity = 12
                    },
                    new Book
                    {
                        Name = "Eugenija Grande",
                        ArticleCode = "BK-015",
                        Description = "Priča o skromnoj i požrtvovanoj Eugeniji koja živi u senci škrtog oca u provincijskoj Francuskoj.",
                        Isbn = "978-86-519-1235-4",
                        NumberOfPages = 320,
                        PublicationYear = 1833,
                        Category = categories[0],
                        Author = authors[4],
                        Publisher = publishers[2],
                        Image = "evgenija_grande.jpg",
                        Quantity = 9
                    },
                    new Book
                    {
                        Name = "Izgubljene iluzije",
                        ArticleCode = "BK-016",
                        Description = "Priča o mladom pesniku Lisijenu i njegovom moralnom padu u ambicioznom pariskom društvu.",
                        Isbn = "978-86-519-1236-1",
                        NumberOfPages = 696,
                        PublicationYear = 1843,
                        Category = categories[0],
                        Author = authors[4],
                        Publisher = publishers[3],
                        Image = "izgubljeneiluzije.jpg",
                        Quantity = 7
                    },
                    new Book
                    {
                        Name = "Sjaj i beda kurtizana",
                        ArticleCode = "BK-017",
                        Description = "Nastavak priče o Lisijenu, ispunjen intrigama, ljubavlju i propašću u pariskom polusvetu.",
                        Isbn = "978-86-519-1237-8",
                        NumberOfPages = 720,
                        PublicationYear = 1847,
                        Category = categories[0],
                        Author = authors[4],
                        Publisher = publishers[3],
                        Image = "sjajibedakrtizana.jpg",
                        Quantity = 6
                    },
                    new Book
                    {
                        Name = "Zapisi iz mrtvog doma",
                        ArticleCode = "BK-018",
                        Description = "Autobiografski roman zasnovan na piščevom iskustvu robije u Sibiru, prikaz života osuđenika.",
                        Isbn = "978-86-521-0237-2",
                        NumberOfPages = 384,
                        PublicationYear = 1862,
                        Category = categories[1],
                        Author = authors[0],
                        Publisher = publishers[0],
                        Image = "zapisiizmrtvogdomavv.webp",
                        Quantity = 10
                    },
                    new Book
                    {
                        Name = "Demoni",
                        ArticleCode = "BK-019",
                        Description = "Politički roman o revolucionarnim idejama i njihovim razornim posledicama u ruskoj provinciji.",
                        Isbn = "978-86-521-0238-9",
                        NumberOfPages = 768,
                        PublicationYear = 1872,
                        Category = categories[1],
                        Author = authors[0],
                        Publisher = publishers[0],
                        Image = "demoni.jpg",
                        Quantity = 5
                    },
                    new Book
                    {
                        Name = "Detinjstvo, Dečaštvo, Mladost",
                        ArticleCode = "BK-020",
                        Description = "Autobiografska trilogija u kojoj Tolstoj opisuje odrastanje i formiranje ličnosti mladog plemića.",
                        Isbn = "978-86-521-0569-4",
                        NumberOfPages = 432,
                        PublicationYear = 1856,
                        Category = categories[1],
                        Author = authors[1],
                        Publisher = publishers[0],
                        Image = "detinjstvodecanstvomladost.jpg",
                        Quantity = 8
                    },
                    
                };

                var prices = new List<Price>
                {
                    new Price { Amount = 850.00m, Date = DateTime.UtcNow, Book = books[0] },
                    new Price { Amount = 1200.00m, Date = DateTime.UtcNow, Book = books[1] },
                    new Price { Amount = 650.00m, Date = DateTime.UtcNow, Book = books[2] },
                    new Price { Amount = 750.00m, Date = DateTime.UtcNow, Book = books[3] },
                    new Price { Amount = 700.00m, Date = DateTime.UtcNow, Book = books[4] },
                    new Price { Amount = 650.00m, Date = DateTime.UtcNow, Book = books[5] },
                    new Price { Amount = 950.00m, Date = DateTime.UtcNow, Book = books[6] },
                    new Price { Amount = 1100.00m, Date = DateTime.UtcNow, Book = books[7] },
                    new Price { Amount = 1250.00m, Date = DateTime.UtcNow, Book = books[8] },
                    new Price { Amount = 680.00m, Date = DateTime.UtcNow, Book = books[9] },
                    new Price { Amount = 640.00m, Date = DateTime.UtcNow, Book = books[10] },
                    new Price { Amount = 720.00m, Date = DateTime.UtcNow, Book = books[11] },
                    new Price { Amount = 890.00m, Date = DateTime.UtcNow, Book = books[12] },
                    new Price { Amount = 700.00m, Date = DateTime.UtcNow, Book = books[13] },
                    new Price { Amount = 600.00m, Date = DateTime.UtcNow, Book = books[14] },
                    new Price { Amount = 780.00m, Date = DateTime.UtcNow, Book = books[15] },
                    new Price { Amount = 800.00m, Date = DateTime.UtcNow, Book = books[16] },
                    new Price { Amount = 670.00m, Date = DateTime.UtcNow, Book = books[17] },
                    new Price { Amount = 900.00m, Date = DateTime.UtcNow, Book = books[18] },
                    new Price { Amount = 690.00m, Date = DateTime.UtcNow, Book = books[19] },
                     
                };

                var discountNames = new List<DiscountName>
                {
                    new DiscountName { Name = "Letnja akcija" },
                    new DiscountName { Name = "Novogodisnji popust" },
                    new DiscountName { Name = "Black Friday" }
                };

                var discounts = new List<Discount>
                {
                    new Discount
                    {
                        Percentage = 10,
                        DateFrom = DateTime.UtcNow,
                        DateTo = DateTime.UtcNow.AddDays(30),
                        Book = books[1],
                        DiscountName = discountNames[0]
                    },
                    new Discount
                    {
                        Percentage = 15,
                        DateFrom = DateTime.UtcNow,
                        DateTo = DateTime.UtcNow.AddDays(30),
                        Book = books[3],
                        DiscountName = discountNames[2]
                    },
                    new Discount
                    {
                        Percentage = 20,
                        DateFrom = DateTime.UtcNow,
                        DateTo = DateTime.UtcNow.AddDays(30),
                        Book = books[5],
                        DiscountName = discountNames[1]
                    }
                };

                var cities = new List<City>
                {
                    new City { Name = "Beograd" },
                    new City { Name = "Novi Sad" },
                    new City { Name = "Nis" },
                    new City { Name = "Kragujevac" }
                };

                var statuses = new List<Status>
                {
                    new Status { Name = "Na cekanju" },
                    new Status { Name = "U obradi" },
                    new Status { Name = "Poslato" },
                    new Status { Name = "Isporuceno" },
                    new Status { Name = "Otkazano" }
                };

                var users = new List<User>
                {
                    new User
                    {
                        FirstName = "Admin",
                        LastName = "Admin",
                        Email = "admin@email.com",
                        Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                        Phone = "0600000000",
                        Address = "Adminova 1",
                        City = cities[0],
                        Role = roleAdmin,
                        ActivatedAt = DateTime.UtcNow,  
                    },
                    new User
                    {
                        FirstName = "Marko",
                        LastName = "Markovic",
                        Email = "marko@email.com",
                        Password = BCrypt.Net.BCrypt.HashPassword("marko123"),
                        Phone = "0641234567",
                        Address = "Knez Mihailova 1",
                        City = cities[0],
                        Role = roleUser,
                        ActivatedAt = DateTime.UtcNow,
                    },
                    new User
                    {
                        FirstName = "Jovana",
                        LastName = "Jovanovic",
                        Email = "jovana@email.com",
                        Password = BCrypt.Net.BCrypt.HashPassword("jovana123"),
                        Phone = "0659876543",
                        Address = "Bulevar Oslobodjenja 25",
                        City = cities[1],
                        Role = roleUser,
                        ActivatedAt = DateTime.UtcNow,
                    },
                    new User
                    {
                        FirstName = "Nikola",
                        LastName = "Nikolic",
                        Email = "nikola@email.com",
                        Password = BCrypt.Net.BCrypt.HashPassword("nikola123"),
                        Phone = "0631112233",
                        Address = "Obrenoviceva 10",
                        City = cities[2],
                        Role = roleUser,
                        ActivatedAt = DateTime.UtcNow,
                    }
                };

                var orders = new List<Order>
                {
                    new Order
                    {
                        Date = DateTime.UtcNow.AddDays(-5),
                        Status = statuses[3],
                        User = users[0]
                    },
                    new Order
                    {
                        Date = DateTime.UtcNow.AddDays(-2),
                        Status = statuses[2],
                        User = users[1]
                    },
                    new Order
                    {
                        Date = DateTime.UtcNow,
                        Status = statuses[0],
                        User = users[0]
                    }
                };

                var orderItems = new List<OrderItem>
                {
                    new OrderItem { Quantity = 1, Price = 850.00m, Order = orders[0], Book = books[0] },
                    new OrderItem { Quantity = 1, Price = 1200.00m, Order = orders[0], Book = books[1] },
                    new OrderItem { Quantity = 2, Price = 650.00m, Order = orders[1], Book = books[2] },
                    new OrderItem { Quantity = 1, Price = 750.00m, Order = orders[2], Book = books[3] }
                };

                var ratings = new List<Rating>
                {
                    new Rating { Value = 5, Comment = "Remek-delo, nezaboravan roman.", CreatedAt = DateTime.UtcNow, User = users[0], Book = books[0] },
                    new Rating { Value = 4, Comment = "Epski roman, malo predugačak ali veličanstven.", CreatedAt = DateTime.UtcNow, User = users[0], Book = books[1] },
                    new Rating { Value = 5, Comment = "Savršen roman, čitala sam ga više puta.", CreatedAt = DateTime.UtcNow, User = users[1], Book = books[2] },
                    new Rating { Value = 3, Comment = "Dobra knjiga, ali nije moj stil.", CreatedAt = DateTime.UtcNow, User = users[0], Book = books[3] }
                };

                context.UseCases.AddRange(useCases);
                context.Roles.AddRange(roleUser, roleAdmin);
                context.Categories.AddRange(categories);
                context.Authors.AddRange(authors);
                context.Publishers.AddRange(publishers);
                context.Books.AddRange(books);
                context.Prices.AddRange(prices);
                context.DiscountNames.AddRange(discountNames);
                context.Discounts.AddRange(discounts);
                context.Cities.AddRange(cities);
                context.Statuses.AddRange(statuses);
                context.Users.AddRange(users);
                context.Orders.AddRange(orders);
                context.OrderItems.AddRange(orderItems);
                context.Ratings.AddRange(ratings);

                context.SaveChanges();

                return StatusCode(201, "Podaci uspesno dodati");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Doslo je do greske", details = ex.Message, inner = ex.InnerException?.Message, innerInner = ex.InnerException?.InnerException?.Message });
            }
        }
    }
}
