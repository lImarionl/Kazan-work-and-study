using Microsoft.EntityFrameworkCore;
using KazanWork.Api.Repositories.Tables;

namespace KazanWork.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<WorkStudyPlace> Places => Set<WorkStudyPlace>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<WorkStudyPlace>().HasData(
            new WorkStudyPlace { Id = 1, Name = "Национальная библиотека РТ", Type = "Library", Address = "ул. Пушкина, 86, Казань", Description = "Современное пространство для учебы и работы с панорамным видом на Казанку. Бесплатный вход, отличный Wi-Fi.", ImageUrl = "/images/place_1.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Low", AverageCheck = 0, PowerOutletsRating = 4.5, Latitude = 55.799787, Longitude = 49.127815 },
            new WorkStudyPlace { Id = 2, Name = "ИТ-парк им. Башира Рамеева", Type = "Coworking", Address = "ул. Спартаковская, 2, Казань", Description = "Крупнейший технологический хаб с просторным бесплатным холлом.", ImageUrl = "/images/place_2.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 500, PowerOutletsRating = 5.0, Latitude = 55.779774, Longitude = 49.130985 },
            new WorkStudyPlace { Id = 3, Name = "Смена", Type = "Library", Address = "ул. Бурхана Шахиди, 7, Казань", Description = "Центр современной культуры, книжный магазин и кофейня.", ImageUrl = "/images/place_3.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 400, PowerOutletsRating = 3.5, Latitude = 55.789139, Longitude = 49.102604 },
            new WorkStudyPlace { Id = 4, Name = "Skuratov Coffee (Баумана)", Type = "Cafe", Address = "ул. Баумана, 9, Казань", Description = "Популярная кофейня с отличным кофе.", ImageUrl = "/images/place_4.jpg", HasWifi = true, HasFood = true, NoiseLevel = "High", AverageCheck = 600, PowerOutletsRating = 4.0, Latitude = 55.792226, Longitude = 49.111812 },
            new WorkStudyPlace { Id = 5, Name = "Коворкинг Grow Up", Type = "Coworking", Address = "ул. Айвазовского, 3А, Казань", Description = "Современный коворкинг с переговорными комнатами.", ImageUrl = "/images/place_5.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Low", AverageCheck = 800, PowerOutletsRating = 5.0, Latitude = 55.786518, Longitude = 49.141753 },
            new WorkStudyPlace { Id = 6, Name = "Coffee Like (КФУ)", Type = "Cafe", Address = "ул. Кремлевская, 18, Казань", Description = "Небольшая кофейня прямо у главного здания КФУ.", ImageUrl = "/images/place_6.jpg", HasWifi = true, HasFood = true, NoiseLevel = "High", AverageCheck = 350, PowerOutletsRating = 2.5, Latitude = 55.790938, Longitude = 49.121731 },
            new WorkStudyPlace { Id = 7, Name = "Коворкинг Телеграф Space", Type = "Coworking", Address = "ул. Пушкина, 54, Казань", Description = "Уютное пространство для работы в центре города, стильный интерьер.", ImageUrl = "/images/place_7.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Low", AverageCheck = 600, PowerOutletsRating = 4.8, Latitude = 55.793835, Longitude = 49.125134 },
            new WorkStudyPlace { Id = 8, Name = "Navigator Campus", Type = "Coworking", Address = "ул. Мусина, 61В, Казань", Description = "Технопарк и коворкинг на квартале, удобен для стартапов.", ImageUrl = "/images/place_8.jpg", HasWifi = true, HasFood = false, NoiseLevel = "Low", AverageCheck = 500, PowerOutletsRating = 5.0, Latitude = 55.827453, Longitude = 49.135242 },
            new WorkStudyPlace { Id = 9, Name = "Штаб", Type = "Coworking", Address = "ул. Татарстан, 20, Казань", Description = "Культовое место для креативного класса Казани.", ImageUrl = "/images/place_9.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 450, PowerOutletsRating = 4.0, Latitude = 55.782061, Longitude = 49.115456 },
            new WorkStudyPlace { Id = 10, Name = "Botanica Coffee", Type = "Cafe", Address = "ул. Жуковского, 6, Казань", Description = "Тихая кофейня с обилием зелени. Идеально для работы с ноутом.", ImageUrl = "/images/place_10.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Low", AverageCheck = 400, PowerOutletsRating = 4.2, Latitude = 55.796033, Longitude = 49.127814 },
            new WorkStudyPlace { Id = 11, Name = "Ранняя пташка", Type = "Cafe", Address = "ул. Астрономическая, 17, Казань", Description = "Известная спешалти кофейня, часто многолюдно.", ImageUrl = "/images/place_11.jpg", HasWifi = true, HasFood = true, NoiseLevel = "High", AverageCheck = 500, PowerOutletsRating = 3.8, Latitude = 55.790924, Longitude = 49.116674 },
            new WorkStudyPlace { Id = 12, Name = "Библиотека КФУ им. Лобачевского", Type = "Library", Address = "ул. Кремлевская, 35, Казань", Description = "Историческая библиотека для студентов, строгая тишина.", ImageUrl = "/images/place_12.jpg", HasWifi = true, HasFood = false, NoiseLevel = "Low", AverageCheck = 0, PowerOutletsRating = 3.0, Latitude = 55.788544, Longitude = 49.120025 },
            new WorkStudyPlace { Id = 13, Name = "Surf Coffee x Muses", Type = "Cafe", Address = "ул. Пушкина, 5, Казань", Description = "Стильная серферская кофейня, атмосферно, много фрилансеров.", ImageUrl = "/images/place_13.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 450, PowerOutletsRating = 4.5, Latitude = 55.788914, Longitude = 49.122851 },
            new WorkStudyPlace { Id = 14, Name = "Кофейня Нефть", Type = "Cafe", Address = "ул. Декабристов, 85, Казань", Description = "Уютное место на правом берегу Казанки.", ImageUrl = "/images/place_14.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 350, PowerOutletsRating = 3.5, Latitude = 55.827984, Longitude = 49.094567 },
            new WorkStudyPlace { Id = 15, Name = "Skuratov Coffee (Декабристов)", Type = "Cafe", Address = "ул. Декабристов, 85Б, Казань", Description = "Просторная кофейня с большими окнами.", ImageUrl = "/images/place_15.jpg", HasWifi = true, HasFood = true, NoiseLevel = "High", AverageCheck = 600, PowerOutletsRating = 4.0, Latitude = 55.828114, Longitude = 49.094767 },
            new WorkStudyPlace { Id = 16, Name = "ИТ-парк (Петербургская)", Type = "Coworking", Address = "ул. Петербургская, 52, Казань", Description = "Старый ИТ-парк, классический коворкинг для ИТ-специалистов.", ImageUrl = "/images/place_16.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 500, PowerOutletsRating = 4.8, Latitude = 55.780133, Longitude = 49.135431 },
            new WorkStudyPlace { Id = 17, Name = "Центральная библиотека Казани", Type = "Library", Address = "ул. Вишневского, 10, Казань", Description = "Публичная городская библиотека, тихо и бесплатно.", ImageUrl = "/images/place_17.jpg", HasWifi = false, HasFood = false, NoiseLevel = "Low", AverageCheck = 0, PowerOutletsRating = 2.0, Latitude = 55.788544, Longitude = 49.150025 },
            new WorkStudyPlace { Id = 18, Name = "Маяковский. Желтая кофта", Type = "Cafe", Address = "ул. Маяковского, 24А, Казань", Description = "Легендарное арт-кафе, днем можно спокойно поработать.", ImageUrl = "/images/place_18.jpg", HasWifi = true, HasFood = true, NoiseLevel = "High", AverageCheck = 400, PowerOutletsRating = 3.5, Latitude = 55.790938, Longitude = 49.135731 },
            new WorkStudyPlace { Id = 19, Name = "WorkSpace", Type = "Coworking", Address = "ул. Пушкина, 29, Казань", Description = "Небольшой коворкинг в центре с хорошим интернетом.", ImageUrl = "/images/place_19.jpg", HasWifi = true, HasFood = false, NoiseLevel = "Low", AverageCheck = 700, PowerOutletsRating = 5.0, Latitude = 55.795835, Longitude = 49.123134 },
            new WorkStudyPlace { Id = 20, Name = "Skuratov Coffee (Щапова)", Type = "Cafe", Address = "ул. Щапова, 14, Казань", Description = "Отличная кофейня в тихом центре, много мест для работы.", ImageUrl = "/images/place_20.jpg", HasWifi = true, HasFood = true, NoiseLevel = "Medium", AverageCheck = 550, PowerOutletsRating = 4.5, Latitude = 55.794226, Longitude = 49.131812 }
        );
    }
}
