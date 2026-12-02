using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class App : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Autor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Imie = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Nazwisko = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ksiazka",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tytul = table.Column<string>(type: "TEXT", nullable: false),
                    RokWydania = table.Column<int>(type: "INTEGER", nullable: false),
                    Gatunek = table.Column<string>(type: "TEXT", nullable: false),
                    Jezyk = table.Column<string>(type: "TEXT", nullable: false),
                    AutorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ksiazka", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ksiazka_Autor_AutorId",
                        column: x => x.AutorId,
                        principalTable: "Autor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "b96445b7-beaf-4a8a-bdbc-075bdecae61b", "0d7c1270-9268-40aa-bc00-ee4e88ad7940", "Bibliotekarz", "BIBLIOTEKARZ" },
                    { "u96665b7-heaa-4g8a-bdbc-031bdecae6sb", "0d7c1270-9268-40aa-bc00-ee4e88ad7940", "Czytelnik", "CZYTELNIK" }
                });

            migrationBuilder.InsertData(
                table: "Autor",
                columns: new[] { "Id", "Imie", "Nazwisko" },
                values: new object[,]
                {
                    { 1, "Ranpo", "Edogawa" },
                    { 2, "Akiko", "Yosano" },
                    { 3, "Chuuya", "Nakahara" },
                    { 4, "Ryunosuke", "Akutagawa" },
                    { 5, "Doppo", "Kunikida" },
                    { 6, "Atsushi", "Nakajima" },
                    { 7, "Junichiro", "Tanizaki" },
                    { 8, "Ango", "Sakaguchi" },
                    { 9, "Yukichi", "Fukuzawa" },
                    { 10, "Teruko", "Okura" },
                    { 11, "Anya", "Koda" },
                    { 12, "Yukito", "Ayatsuji" },
                    { 13, "Ichiyou", "Higuchi" },
                    { 14, "Katai", "Tayama" },
                    { 15, "Kenj", "Miyazawa" },
                    { 16, "Kyouka", "Izumi" },
                    { 17, "Kyūsaku", "Yumeno" },
                    { 18, "Koyo", "Ozaki" },
                    { 19, "Michizou", "Tachihara" },
                    { 20, "Mizuki", "Tsujimura" },
                    { 21, "Motojirou", "Kajii" },
                    { 22, "Mushitarou", "Oguri" },
                    { 23, "Soseki", "Natsume" },
                    { 24, "Haruki", "Murakami" },
                    { 25, "Ougai", "Mori" },
                    { 26, "Ryuro", "Hirotsu" },
                    { 27, "Tatsuhiko", "Shibusawa" },
                    { 28, "Tecchou", "Suehiro" },
                    { 29, "Sakunosuke", "Oda" },
                    { 30, "Osamu", "Dazai" }
                });

            migrationBuilder.InsertData(
                table: "Ksiazka",
                columns: new[] { "Id", "AutorId", "Gatunek", "Jezyk", "RokWydania", "Tytul" },
                values: new object[,]
                {
                    { 1, 1, "Kryminał", "polski", 2024, "Demon z samotnej wyspy" },
                    { 2, 1, "Kryminał", "angielski", 2022, "The Demon of the Lonely Isle" },
                    { 3, 1, "Kryminał", "angielski", 2024, "Gold Mask" },
                    { 4, 1, "Kryminał", "angielski", 2023, "The Black Lizard" },
                    { 5, 1, "Kryminał", "angielski", 2023, "Beast in the Shadows" },
                    { 6, 1, "Horror", "polski", 2019, "Gąsienica" },
                    { 7, 1, "Horror", "angielski", 2019, "The Caterpillar" },
                    { 8, 1, "Horror", "angielski", 2015, "Moju: The Blind Beast" },
                    { 9, 1, "Horror", "angielski", 2012, "Japanese Tales of Mystery and Imagination" },
                    { 10, 1, "Kryminał", "angielski", 2012, "The Fiend with Twenty Faces" },
                    { 11, 1, "Horror", "angielski", 1962, "Japanese Tales of Mystery & Imagination" },
                    { 12, 1, "Horror", "angielski", 2019, "The Human Chair" },
                    { 13, 2, "Poezja", "polski", 2025, "Splątane włosy" },
                    { 14, 2, "Poezja", "angielski", 1997, "River of Stars" },
                    { 15, 2, "Poezja", "angielski", 2020, "Tangled Hair" },
                    { 16, 2, "Literatura faktu", "angielski", 2001, "Travels in Manchuria and Mongolia" },
                    { 17, 2, "Poezja", "angielski", 1986, "Night Fading to Pale Rose" },
                    { 18, 3, "Poezja", "angielski", 1993, "The Poems of Nakahara Chuuya" },
                    { 19, 3, "Poezja", "angielski", 2002, "Poems of the goat" },
                    { 20, 3, "Poezja", "angielski", 2025, "Songs of Bygone Days" },
                    { 21, 4, "Literatura piękna", "polski", 2019, "Koła zębate. Wybór opowiadań" },
                    { 22, 4, "Literatura piękna", "angielski", 2015, "The Life of a Stupid Man" },
                    { 23, 4, "Literatura piękna", "polski", 2015, "Życie szaleńca i inne opowiadaia" },
                    { 24, 4, "Literatura piękna", "angielski", 2012, "3 Strange Tales" },
                    { 25, 4, "Literatura piękna", "angielski", 2009, "Rashomon and Seventeen Other Stories" },
                    { 26, 4, "Literatura piękna", "angielski", 1981, "Japanese Short Stories" },
                    { 27, 4, "Literatura piękna", "polski", 1963, "Kappy" },
                    { 28, 4, "Literatura piękna", "angielski", 2023, "Kappa" },
                    { 29, 4, "Literatura piękna", "angielski", 2022, "Hell Screen" },
                    { 30, 4, "Literatura piękna", "angielski", 2023, "Murder in the Age of Enlightenment: Essential Stories" },
                    { 31, 4, "Literatura piękna", "angielski", 2018, "Rashomon and Other Stories" },
                    { 32, 5, "Literatura piękna", "angielski", 1983, "River mist and other stories" },
                    { 33, 6, "Fikcja historyczna", "angielski", 2011, "The Moon Over the Mountain, and Other Stories" },
                    { 34, 6, "Fikcja historyczna", "angielski", 1965, "Light, Wind and Dreams" },
                    { 35, 7, "Esej", "polski", 2025, "Pochwała cienia" },
                    { 36, 7, "Esej", "angielski", 2017, "In Praise of Shadows" },
                    { 37, 7, "Literatura piękna", "polski", 2019, "Miłość głupca" },
                    { 38, 7, "Literatura piękna", "angielski", 2001, "Naomi" },
                    { 39, 7, "Literatura piękna", "angielski", 2023, "The Siren’s Lament" },
                    { 40, 7, "Literatura piękna", "angielski", 1994, "Quicksand" },
                    { 41, 7, "Literatura piękna", "angielski", 2022, "Longing and Other Stories" },
                    { 42, 7, "Literatura piękna", "polski", 2018, "Dziennik szalonego starca" },
                    { 43, 7, "Literatura piękna", "angielski", 2000, "Diary of a Mad Old Man" },
                    { 44, 7, "Kryminał", "angielski", 2018, "In Black and White: A Novel" },
                    { 45, 7, "Powieść historyczna", "angielski", 2019, "The Maids" },
                    { 46, 7, "Literatura piękna", "angielski", 2019, "Devils in Daylight" },
                    { 47, 7, "Literatura piękna", "angielski", 2001, "Some Prefer Nettles" },
                    { 48, 7, "Literatura piękna", "polski", 2020, "Klucz" },
                    { 49, 7, "Literatura piękna", "angielski", 2000, "The Key" },
                    { 50, 8, "Literatura piękna", "polski", 2021, "W lesie pod wiśniami w pełnym rozkwicie" },
                    { 51, 8, "Kryminał", "angielski", 2022, "The Nonserial Murders" },
                    { 52, 8, "Literatura piękna", "angielski", 2019, "Short Stories And Novellas of Ango Sakaguchi" },
                    { 53, 9, "Literatura faktu", "polski", 2020, "Pełne opisanie krajów świata" },
                    { 54, 9, "Literatura faktu", "angielski", 2013, "An Encouragement of Learning" },
                    { 55, 9, "Filozofia społeczna", "angielski", 2009, "An Outline of a Theory of Civilization" },
                    { 56, 10, "Literatura piękna", "japoński", 2012, "Yoei" },
                    { 57, 11, "Esej", "polski", 2025, "Drzewa" },
                    { 58, 11, "Esej", "angielski", 2026, "Tree" },
                    { 59, 11, "Fikcja", "angielski", 1993, "Flowing" },
                    { 60, 12, "Kryminał", "angielski", 2015, "The Decagon House Murders" },
                    { 61, 12, "Kryminał", "angielski", 2023, "The Mill House Murders" },
                    { 62, 12, "Kryminał", "angielski", 2024, "The Labyrinth House Murders" },
                    { 63, 12, "Kryminał", "angielski", 2025, "The Clock House Murders" },
                    { 64, 13, "Literatura piękna", "polski", 2015, "Na rozstaju. Wybór opowiadań" },
                    { 65, 13, "Fikcja", "angielski", 2026, "Troubled Waters" },
                    { 66, 13, "Literatura piękna", "angielski", 2025, "The Thirteenth Night" },
                    { 67, 13, "Literatura piękna", "angielski", 2023, "On the Last Day of the Year" },
                    { 68, 13, "Literatura piękna", "angielski", 1992, "In The Shade of Spring Leaves" },
                    { 69, 14, "Fikcja", "angielski", 2023, "Futon" },
                    { 70, 14, "Autobiografia", "angielski", 1987, "Literary Life in Tōkyō 1885-1915" },
                    { 71, 14, "Fikcja", "angielski", 1984, "Country teacher" },
                    { 72, 15, "Fantasy", "angielski", 1997, "Once And Forever: The Tales of Kenji Miyazawa" },
                    { 73, 15, "Fantasy", "angielski", 2022, "Night Train to the Stars" },
                    { 74, 15, "Fantasy", "japoński", 2008, "Kaze no Matasaburō" },
                    { 75, 15, "Poezja", "angielski", 2008, "Strong In the Rain" },
                    { 76, 15, "Fantasy", "polski", 2020, "Noc na kolei galaktycznej i inne baśnie" },
                    { 77, 15, "Fantasy", "polski", 2024, "Wieczór festiwalu i inne baśnie" },
                    { 78, 15, "Fantasy", "polski", 2017, "Jadłodajnia o licznych zleceniach" },
                    { 79, 15, "Fantasy", "angielski", 2010, "The Restaurant of Many Orders" },
                    { 80, 15, "Fantasy", "angielski", 1991, "Night of the Milky Way Railway" },
                    { 81, 16, "Literatura piękna", "japoński", 2010, "Gekashitsu" },
                    { 82, 16, "Literatura piękna", "japoński", 2012, "Onna Keizu" },
                    { 83, 16, "Literatura piękna", "angielski", 2023, "The Surgery Room: Maidens Bookshelf" },
                    { 84, 16, "Literatura piękna", "angielski", 1996, "Japanese gothic tales" },
                    { 85, 17, "Kryminał", "angielski", 2019, "Dogra Magra" },
                    { 86, 17, "Kryminał", "polski", 2021, "Piekło w butelkach" },
                    { 87, 18, "Powieść", "angielski", 2010, "The Gold Demon Volume 1-2" },
                    { 88, 18, "Powieść", "angielski", 2016, "The Gold Demon Volume 3" },
                    { 89, 19, "Poezja", "angielski", 2001, "Of Dawn, Of Dusk: The Poetry of Tachihara Michizo" },
                    { 90, 20, "Fantasy", "angielski", 2021, "Lonely Castle in the Mirror" },
                    { 91, 20, "Fantasy", "angielski", 2025, "Lost Souls Meet Under a Full Moon" },
                    { 92, 20, "Fantasy", "angielski", 2026, "How to Hold Someone In Your Heart" },
                    { 93, 20, "Fantasy", "polski", 2025, "Zamek po drugiej stronie lustra" },
                    { 94, 21, "Literatura piękna", "polski", 2020, "Cytryna" },
                    { 95, 21, "Literatura piękna", "angielski", 2024, "Lemon" },
                    { 96, 21, "Poezja", "angielski", 2021, "The Ascension of K, or Ks Drowning" },
                    { 97, 21, "Fikcja", "angielski", 2020, "Scroll of Darkness" },
                    { 98, 21, "Poezja", "angielski", 2023, "Under the Cherry Blossoms" },
                    { 99, 22, "Kryminał", "angielski", 2018, "Black Death Hall Murders" },
                    { 100, 22, "Kryminał", "angielski", 2020, "Perfect Crime" },
                    { 101, 22, "Kryminał", "angielski", 2015, "Mushitaro Oguri Complete works" },
                    { 102, 23, "Literatura piękna", "polski", 2022, "Sedno rzeczy" },
                    { 103, 23, "Literatura piękna", "angielski", 2010, "Kokoro" },
                    { 104, 23, "Literatura piękna", "polski", 2020, "Miniatury na wiosenne dni" },
                    { 105, 23, "Literatura piękna", "angielski", 2024, "Long Days Short Works" },
                    { 106, 23, "Literatura piękna", "angielski", 2008, "Kusamakura" },
                    { 107, 23, "Literatura piękna", "angielski", 2012, "Botchan" },
                    { 108, 23, "Literatura piękna", "angielski", 2009, "Sanshirō" },
                    { 109, 23, "Fantasy", "angielski", 2015, "Ten Nights Dreaming: And The Cat’s Grave" },
                    { 110, 23, "Literatura piękna", "angielski", 2011, "I Am a Cat Volume 1-3" },
                    { 111, 24, "Literatura piękna", "angielski", 2024, "Norwegian Wood" },
                    { 112, 24, "Literatura piękna", "polski", 2024, "Norwegian Wood" },
                    { 113, 24, "Literatura piękna", "polski", 2019, "Kafka nad morzem" },
                    { 114, 24, "Literatura piękna", "angielski", 2006, "Kafka on the Shore" },
                    { 115, 24, "Literatura piękna", "polski", 2010, "Kronika ptaka nakręcacza" },
                    { 116, 24, "Literatura piękna", "angielski", 1999, "The Wind-Up Bird Chronicle" },
                    { 117, 25, "Literatura piękna", "polski", 2022, "Zarządca Sanshō" },
                    { 118, 25, "Literatura piękna", "angielski", 1997, "Vita Sexualis" },
                    { 119, 25, "Literatura piękna", "angielski", 2012, "takasebune" },
                    { 120, 25, "Fikcja", "angielski", 2010, "The Dancing Girl" },
                    { 121, 25, "Fikcja", "angielski", 2000, "The Wild Geese" },
                    { 122, 25, "Literatura piękna", "polski", 2021, "Dzika gęś" },
                    { 123, 25, "Fikcja", "angielski", 2024, "The Abe Family" },
                    { 124, 25, "Fikcja", "angielski", 2022, "Shibue Chusai" },
                    { 125, 25, "Fikcja", "angielski", 2004, "Seinen" },
                    { 126, 26, "Literatura piękna", "japoński", 2012, "Imado shinju" },
                    { 127, 26, "Literatura piękna", "japoński", 2012, "Purattofomu" },
                    { 128, 27, "Fantasy", "angielski", 2024, "Takaokas Travels" },
                    { 129, 28, "Literatura polityczna", "angielski", 2020, "Plum Blossoms in the Snow" },
                    { 130, 28, "Literatura polityczna", "angielski", 2024, "Songbirds Among Flowers" },
                    { 131, 29, "Literatura piękna", "polski", 2021, "Wiwat małżeństwo" },
                    { 132, 29, "Literatura piękna", "angielski", 1997, "Hurray For Marriage" },
                    { 133, 29, "Literatura piękna", "angielski", 1994, "Stories of Osaka Life" },
                    { 134, 30, "Literatura piękna", "polski", 2020, "Zatracenie" },
                    { 135, 30, "Literatura piękna", "angielski", 2019, "No Longer Human" },
                    { 136, 30, "Literatura piękna", "polski", 2019, "Zmierzch" },
                    { 137, 30, "Literatura piękna", "angielski", 1968, "The Setting Sun" },
                    { 138, 30, "Literatura piękna", "polski", 2019, "Uczennica" },
                    { 139, 30, "Literatura piękna", "angielski", 2012, "Schoolgirl" },
                    { 140, 30, "Literatura piękna", "polski", 2024, "Powrót do Tsugaru" },
                    { 141, 30, "Literatura piękna", "angielski", 1988, "Return to Tsugaru" },
                    { 142, 30, "Literatura piękna", "angielski", 2023, "The Flowers of Buffoonery" },
                    { 143, 30, "Literatura piękna", "polski", 2022, "Liście" },
                    { 144, 30, "Literatura piękna", "angielski", 2000, "Leaves" },
                    { 145, 30, "Literatura piękna", "polski", 2020, "Owoce wiśni" },
                    { 146, 30, "Literatura piękna", "angielski", 2017, "The Story of a Pet Dog" },
                    { 147, 30, "Fantasy", "angielski", 2012, "Blue Bamboo: Tales by Dazai Osamu" },
                    { 148, 30, "Literatura piękna", "angielski", 2015, "Goodbye" },
                    { 149, 30, "Literatura piękna", "polski", 2020, "Goodbye i wybrane opowiadania" },
                    { 150, 30, "Literatura piękna", "polski", 2019, "Otogizōshi. Księga japońskich opowieści" },
                    { 151, 30, "Literatura piękna", "angielski", 2017, "Run, Melos" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ksiazka_AutorId",
                table: "Ksiazka",
                column: "AutorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Ksiazka");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Autor");
        }
    }
}
