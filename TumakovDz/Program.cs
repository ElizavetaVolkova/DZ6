namespace File
{
    public enum Illness { Schizophrenia, Depression, BipolarDisorder, Neurosis, Alcoholism } //положить в папки не получилось
    public enum Medicine { Chocolate, Fluoxetine, Amitriptyline, Hydroxyzine, CheeringUp }

    public abstract class Madman
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public Illness Illness { get; set; }
        public string Reason { get; set; }
        public Medicine Medicine { get; set; }
        public int Age { get; set; }
        public string Doctor { get; set; }

        // Поля для хранения индивидуальных данных
        protected List<string> forbiddenWords;
        protected string therapyDescription;
        protected int treatmentDuration;

        public Madman() { }
        public abstract bool IsDangerous();
        public List<string> GetForbiddenWords() => forbiddenWords;
        public int GetTreatmentDuration() => treatmentDuration;
        public abstract bool CanHaveVisitors();

        public string GetTherapyDescription() => therapyDescription;

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Фамилия: {Surname}");
            Console.WriteLine($"Заболевание: {Illness}");
            Console.WriteLine($"Причина: {Reason}");
            Console.WriteLine($"Терапия: {Medicine}");
            Console.WriteLine($"Возраст: {Age}");
            Console.WriteLine($"Доктор: {Doctor}");
            Console.WriteLine($"Опасен: {(IsDangerous() ? "Да" : "Нет")}");
            Console.WriteLine($"Может иметь посетителей: {(CanHaveVisitors() ? "Да" : "Нет")}");
            Console.WriteLine($"Описание терапии: {therapyDescription}");
            Console.WriteLine("Запрещенные слова:");
            foreach (var word in forbiddenWords)
            {
                Console.WriteLine($"  - {word}");
            }
            Console.WriteLine($"Длительность лечения: {treatmentDuration} дней");
            Console.WriteLine("==============================");
        }
    }
    public class MyNeighbour : Madman
    {
        public MyNeighbour(string name, string surname, string reason, int age, string doctor)
        {
            Name = name;
            Surname = surname;
            Illness = Illness.BipolarDisorder;
            Reason = reason;
            Medicine = Medicine.Chocolate;
            Age = age;
            Doctor = doctor;
            // Данные для первого конструктора
            forbiddenWords = new List<string> { "C#", "1010", "первая пара", "конфеты кончились" };
            therapyDescription = ("Необходимы конкретные препараты! Milka с банановой начинкой + сплетни");
            treatmentDuration = 1;
        }
        public MyNeighbour(string name, string surname, string reason, int age, string doctor, Medicine medicine)
        {
            Name = name;
            Surname = surname;
            Illness = Illness.Depression;
            Reason = reason;
            Medicine = medicine;
            Age = age;
            Doctor = doctor;
            // Данные для второго конструктора
            forbiddenWords = new List<string> { "развод", "бывший", "измена", "Никита" };
            therapyDescription = "Интенсивная терапия с дополнительными медикаментами (обсуждение свадьбы соседей)";
            treatmentDuration = 7;
        }
        public override bool IsDangerous() => true;
        public override bool CanHaveVisitors() => true;
        public string GetMoodStatus() => "Крайне нестабильное настроение";
    }
    public class Frenetic : Madman
    {
        public Frenetic(string name, string surname, string reason, int age, string doctor)
        {
            Name = name;
            Surname = surname;
            Illness = Illness.Schizophrenia;
            Reason = reason;
            Medicine = Medicine.Amitriptyline;
            Age = age;
            Doctor = doctor;
            // Данные для первого конструктора
            forbiddenWords = new List<string> { "голоса", "преследование", "заговор", "слежка", "Правительство" };
            therapyDescription = "Базовая терапия против галлюцинаций";
            treatmentDuration = 946;
        }
        public Frenetic(string name, string surname, string reason, int age, string doctor, Medicine medicine)
        {
            Name = name;
            Surname = surname;
            Illness = Illness.Schizophrenia;
            Reason = reason;
            Medicine = medicine;
            Age = age;
            Doctor = doctor;

            // Данные для второго конструктора
            forbiddenWords = new List<string> { "шифрование", "протокол", "безопасность", "хакеры", "сеть" };
            therapyDescription = "Усиленная терапия с дополнительными препаратами";
            treatmentDuration = 1200;
        }
        public override bool IsDangerous() => true;
        public override bool CanHaveVisitors() => false;
        public string GetHallucinationLevel() => "Высокий уровень";
    }
    public class VasyaDvor : Madman
    {
        public VasyaDvor(string name, string surname, string reason, int age, string doctor)
        {
            Name = name;
            Surname = surname;
            Illness = Illness.Alcoholism;
            Reason = reason;
            Medicine = Medicine.Fluoxetine;
            Age = age;
            Doctor = doctor;
            // Данные для первого конструктора
            forbiddenWords = new List<string> { "алкоголь", "водка", "пиво", "выпить", "сейчас придёт Петя" };
            therapyDescription = "Не пускать Петю!";
            treatmentDuration = 650;
        }
        public VasyaDvor(string name, string surname, string reason, int age, string doctor, Medicine medicine)
        {
            Name = name;
            Surname = surname;
            Illness = Illness.Alcoholism;
            Reason = reason;
            Medicine = medicine;
            Age = age;
            Doctor = doctor;
            // Данные для второго конструктора
            forbiddenWords = new List<string> { "водка", "Вася", "алкомаркет", "тост", "застолье" };
            therapyDescription = "Сторогое соблюдение дистанции с Василием";
            treatmentDuration = 900;
        }
        public override bool IsDangerous() => true;
        public override bool CanHaveVisitors() => true;
        public string GetSobrietyStatus() => "В процессе лечения";
    }
    class Program
    {
        static void Main(string[] args)
        {
            var patients = new List<Madman>
            {
                new MyNeighbour("Арина", "Балобанова", "Разработка 'Домино' на C#", 19, "Волкова Елизавета - специалист"),
                new MyNeighbour("Антонина", "Дубровская", "Проблемы в любви", 29, "Подруга", Medicine.Chocolate),
                new Frenetic("Ильдар", "Весёлый", "Генетика", 32, "Доктор Петрова"),
                new Frenetic("Алексей", "Бредов", "Травма", 41, "Доктор Новикова", Medicine.Hydroxyzine),
                new VasyaDvor("Вася", "Дворовый", "Жизненные трудности", 42, "Петя Свой"),
                new VasyaDvor("Петр", "Свой", "Социальные проблемы", 35, "Доктор Смирнов", Medicine.CheeringUp)
            };
            Console.WriteLine("=======Список пациентов=======");
            foreach (var patient in patients)
            {
                patient.DisplayInfo();
            }
        }
    }
}