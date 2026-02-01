using Microsoft.EntityFrameworkCore;

namespace ASPNET_Core_Razor_DZ_1.Models
{
    public class MovieContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public MovieContext(DbContextOptions<MovieContext> options)
           : base(options)
        {
            if (Database.EnsureCreated())
            {
                Movies?.Add(new Movie
                {
                    Title = "Початок",
                    Director = "Крістофер Нолан",
                    Desc = "Злодій, який краде корпоративні секрети за допомогою технології спільного сновидіння, отримує завдання навпаки: посіяти ідею в свідомість генерального директора.",
                    Genre = "Наукова фантастика",
                    ReleaseYear = 2010,
                    Poster = "\\posters\\inception.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Втеча з Шоушенка",
                    Director = "Френк Дарабонт",
                    Desc = "Двоє ув'язнених чоловіків зближуються протягом багатьох років, знаходячи розраду та зрештою спокуту через прості людські вчинки та надію.",
                    Genre = "Драма",
                    ReleaseYear = 1994,
                    Poster = "\\posters\\shawshank.png"
                });

                Movies?.Add(new Movie
                {
                    Title = "Матриця",
                    Director = "Сестри Вачовскі",
                    Desc = "Комп'ютерний хакер дізнається від таємничих повстанців правду про природу своєї реальності та свою роль у війні проти машин, які нею керують.",
                    Genre = "Кіберпанк",
                    ReleaseYear = 1999,
                    Poster = "\\posters\\matrix.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Інтерстеллар",
                    Director = "Крістофер Нолан",
                    Desc = "Група дослідників подорожує крізь червоточину в космосі, намагаючись знайти новий дім для людства та забезпечити його виживання.",
                    Genre = "Наукова фантастика",
                    ReleaseYear = 2014,
                    Poster = "\\posters\\interstellar.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Темний лицар",
                    Director = "Крістофер Нолан",
                    Desc = "Коли загроза, відома як Джокер, сіє хаос серед жителів Готема, Бетмен змушений прийняти найважчий психологічний та фізичний виклик у своїй боротьбі зі злочинністю.",
                    Genre = "Бойовик / Трилер",
                    ReleaseYear = 2008,
                    Poster = "\\posters\\dark_knight.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Форрест Ґамп",
                    Director = "Роберт Земекіс",
                    Desc = "Історичні події США розгортаються на очах чоловіка з Алабами з низьким IQ, який, сам того не розуміючи, впливає на історію, прагнучи возз'єднатися зі своєю коханою.",
                    Genre = "Комедійна драма",
                    ReleaseYear = 1994,
                    Poster = "\\posters\\forrest_gump.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Гладіатор",
                    Director = "Рідлі Скотт",
                    Desc = "Колишній римський генерал стає гладіатором, щоб помститися корумпованому імператору, який вбив його сім'ю та прирік його на рабство.",
                    Genre = "Історичний епос",
                    ReleaseYear = 2000,
                    Poster = "\\posters\\gladiator.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Титанік",
                    Director = "Джеймс Кемерон",
                    Desc = "Сімнадцятирічна аристократка закохується в доброго, але бідного художника на борту розкішного, але приреченого лайнера «Титанік».",
                    Genre = "Мелодрама",
                    ReleaseYear = 1997,
                    Poster = "\\posters\\titanic.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Володар перснів: Хранителі Персня",
                    Director = "Пітер Джексон",
                    Desc = "Скромний гобіт із Ширу та його вісім супутників вирушають у подорож, щоб знищити могутній Єдиний Перстень і врятувати Середзем'я від Темного Володаря Саурона.",
                    Genre = "Фентезі",
                    ReleaseYear = 2001,
                    Poster = "\\posters\\lotr.jpg"
                });

                Movies?.Add(new Movie
                {
                    Title = "Сам удома",
                    Director = "Кріс Коламбус",
                    Desc = "Восьмирічний хлопчик змушений захищати свій будинок від пари грабіжників, коли його родина випадково забуває його вдома, відлітаючи на різдвяні канікули.",
                    Genre = "Сімейна комедія",
                    ReleaseYear = 1990,
                    Poster = "\\posters\\home_alone.jpg"
                });
                SaveChanges();
            }
        }
    }
}
