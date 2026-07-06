using System;
using System.Globalization;

namespace TimeProject
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo uaCulture = new CultureInfo("uk-UA");
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЗАВДАННЯ 1: Поточний час ===");
            DateTime now = DateTime.Now;
            string formattedNow = now.ToString("dddd, dd MMMM yy року, mm 'хв'", uaCulture);
            Console.WriteLine($"Поточний час: {formattedNow}\n");


            Console.WriteLine("=== ЗАВДАННЯ 2: Вік користувача ===");
            Console.Write("Введіть рік народження (РРРР): ");
            int userYear = int.Parse(Console.ReadLine());
            Console.Write("Введіть місяць народження (1-12): ");
            int userMonth = int.Parse(Console.ReadLine());
            Console.Write("Введіть день народження (1-31): ");
            int userDay = int.Parse(Console.ReadLine());

            DateTime userBirthDate = new DateTime(userYear, userMonth, userDay);

            int ageYears = now.Year - userBirthDate.Year;
            if (now < userBirthDate.AddYears(ageYears))
            {
                ageYears--;
            }

            int totalMonths = ((now.Year - userBirthDate.Year) * 12) + now.Month - userBirthDate.Month;
            if (now.Day < userBirthDate.Day)
            {
                totalMonths--;
            }

            Console.WriteLine($"Вам років: {ageYears}");
            Console.WriteLine($"Прожито повних місяців: {totalMonths}\n");


            Console.WriteLine("=== ЗАВДАННЯ 3: Секунди від мого народження ===");
            DateTime myBirthDate = new DateTime(2005, 10, 15, 08, 30, 0);
            TimeSpan timeLived = now - myBirthDate;
            double totalSeconds = timeLived.TotalSeconds;
            Console.WriteLine($"Моя дата народження: {myBirthDate.ToString("g", uaCulture)}");
            Console.WriteLine($"Я прожив(ла): {totalSeconds:N0} секунд\n");


            Console.WriteLine("=== ЗАВДАННЯ 4: Визначення дня тижня для довільної дати ===");
            Console.Write("Введіть рік: ");
            int anyYear = int.Parse(Console.ReadLine());
            Console.Write("Введіть місяць: ");
            int anyMonth = int.Parse(Console.ReadLine());
            Console.Write("Введіть день: ");
            int anyDay = int.Parse(Console.ReadLine());

            DateTime anyDate = new DateTime(anyYear, anyMonth, anyDay);
            string dayOfWeek = anyDate.ToString("dddd", uaCulture);
            Console.WriteLine($"Цей день тижня: {dayOfWeek}\n");


            Console.WriteLine("=== ЗАВДАННЯ 5: Розклад уроків ===");
            int totalLessons = 7;
            int lessonDuration = 45;
            DateTime lessonStart = new DateTime(now.Year, now.Month, now.Day, 8, 30, 0);

            for (int i = 1; i <= totalLessons; i++)
            {
                Console.WriteLine($"{i} урок - {lessonStart.ToString("HH:mm")}");

                int breakDuration = 15;
                if (i == 4)
                {
                    breakDuration = 40;
                }

                lessonStart = lessonStart.AddMinutes(lessonDuration + breakDuration);
            }

            Console.ReadLine();
        }
    }
}
