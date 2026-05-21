using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KazanWork.Api.Migrations
{
    /// <inheritdoc />
    public partial class LocalImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Places",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    HasWifi = table.Column<bool>(type: "boolean", nullable: false),
                    HasFood = table.Column<bool>(type: "boolean", nullable: false),
                    NoiseLevel = table.Column<string>(type: "text", nullable: false),
                    AverageCheck = table.Column<decimal>(type: "numeric", nullable: false),
                    PowerOutletsRating = table.Column<double>(type: "double precision", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Places", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PlaceId = table.Column<int>(type: "integer", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_Places_PlaceId",
                        column: x => x.PlaceId,
                        principalTable: "Places",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "Id", "Address", "AverageCheck", "Description", "HasFood", "HasWifi", "ImageUrl", "Latitude", "Longitude", "Name", "NoiseLevel", "PowerOutletsRating", "Type" },
                values: new object[,]
                {
                    { 1, "ул. Пушкина, 86, Казань", 0m, "Современное пространство для учебы и работы с панорамным видом на Казанку. Бесплатный вход, отличный Wi-Fi.", true, true, "/images/place_1.jpg", 55.799787000000002, 49.127814999999998, "Национальная библиотека РТ", "Low", 4.5, "Library" },
                    { 2, "ул. Спартаковская, 2, Казань", 500m, "Крупнейший технологический хаб с просторным бесплатным холлом.", true, true, "/images/place_2.jpg", 55.779774000000003, 49.130985000000003, "ИТ-парк им. Башира Рамеева", "Medium", 5.0, "Coworking" },
                    { 3, "ул. Бурхана Шахиди, 7, Казань", 400m, "Центр современной культуры, книжный магазин и кофейня.", true, true, "/images/place_3.jpg", 55.789138999999999, 49.102603999999999, "Смена", "Medium", 3.5, "Library" },
                    { 4, "ул. Баумана, 9, Казань", 600m, "Популярная кофейня с отличным кофе.", true, true, "/images/place_4.jpg", 55.792225999999999, 49.111812, "Skuratov Coffee (Баумана)", "High", 4.0, "Cafe" },
                    { 5, "ул. Айвазовского, 3А, Казань", 800m, "Современный коворкинг с переговорными комнатами.", true, true, "/images/place_5.jpg", 55.786518000000001, 49.141753000000001, "Коворкинг Grow Up", "Low", 5.0, "Coworking" },
                    { 6, "ул. Кремлевская, 18, Казань", 350m, "Небольшая кофейня прямо у главного здания КФУ.", true, true, "/images/place_6.jpg", 55.790937999999997, 49.121730999999997, "Coffee Like (КФУ)", "High", 2.5, "Cafe" },
                    { 7, "ул. Пушкина, 54, Казань", 600m, "Уютное пространство для работы в центре города, стильный интерьер.", true, true, "/images/place_7.jpg", 55.793835000000001, 49.125134000000003, "Коворкинг Телеграф Space", "Low", 4.7999999999999998, "Coworking" },
                    { 8, "ул. Мусина, 61В, Казань", 500m, "Технопарк и коворкинг на квартале, удобен для стартапов.", false, true, "/images/place_8.jpg", 55.827452999999998, 49.135241999999998, "Navigator Campus", "Low", 5.0, "Coworking" },
                    { 9, "ул. Татарстан, 20, Казань", 450m, "Культовое место для креативного класса Казани.", true, true, "/images/place_9.jpg", 55.782060999999999, 49.115456000000002, "Штаб", "Medium", 4.0, "Coworking" },
                    { 10, "ул. Жуковского, 6, Казань", 400m, "Тихая кофейня с обилием зелени. Идеально для работы с ноутом.", true, true, "/images/place_10.jpg", 55.796033000000001, 49.127814000000001, "Botanica Coffee", "Low", 4.2000000000000002, "Cafe" },
                    { 11, "ул. Астрономическая, 17, Казань", 500m, "Известная спешалти кофейня, часто многолюдно.", true, true, "/images/place_11.jpg", 55.790923999999997, 49.116674000000003, "Ранняя пташка", "High", 3.7999999999999998, "Cafe" },
                    { 12, "ул. Кремлевская, 35, Казань", 0m, "Историческая библиотека для студентов, строгая тишина.", false, true, "/images/place_12.jpg", 55.788544000000002, 49.120024999999998, "Библиотека КФУ им. Лобачевского", "Low", 3.0, "Library" },
                    { 13, "ул. Пушкина, 5, Казань", 450m, "Стильная серферская кофейня, атмосферно, много фрилансеров.", true, true, "/images/place_13.jpg", 55.788913999999998, 49.122850999999997, "Surf Coffee x Muses", "Medium", 4.5, "Cafe" },
                    { 14, "ул. Декабристов, 85, Казань", 350m, "Уютное место на правом берегу Казанки.", true, true, "/images/place_14.jpg", 55.827984000000001, 49.094566999999998, "Кофейня Нефть", "Medium", 3.5, "Cafe" },
                    { 15, "ул. Декабристов, 85Б, Казань", 600m, "Просторная кофейня с большими окнами.", true, true, "/images/place_15.jpg", 55.828113999999999, 49.094766999999997, "Skuratov Coffee (Декабристов)", "High", 4.0, "Cafe" },
                    { 16, "ул. Петербургская, 52, Казань", 500m, "Старый ИТ-парк, классический коворкинг для ИТ-специалистов.", true, true, "/images/place_16.jpg", 55.780132999999999, 49.135430999999997, "ИТ-парк (Петербургская)", "Medium", 4.7999999999999998, "Coworking" },
                    { 17, "ул. Вишневского, 10, Казань", 0m, "Публичная городская библиотека, тихо и бесплатно.", false, false, "/images/place_17.jpg", 55.788544000000002, 49.150024999999999, "Центральная библиотека Казани", "Low", 2.0, "Library" },
                    { 18, "ул. Маяковского, 24А, Казань", 400m, "Легендарное арт-кафе, днем можно спокойно поработать.", true, true, "/images/place_18.jpg", 55.790937999999997, 49.135731, "Маяковский. Желтая кофта", "High", 3.5, "Cafe" },
                    { 19, "ул. Пушкина, 29, Казань", 700m, "Небольшой коворкинг в центре с хорошим интернетом.", false, true, "/images/place_19.jpg", 55.795834999999997, 49.123134, "WorkSpace", "Low", 5.0, "Coworking" },
                    { 20, "ул. Щапова, 14, Казань", 550m, "Отличная кофейня в тихом центре, много мест для работы.", true, true, "/images/place_20.jpg", 55.794226000000002, 49.131811999999996, "Skuratov Coffee (Щапова)", "Medium", 4.5, "Cafe" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_PlaceId",
                table: "Favorites",
                column: "PlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "Places");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
