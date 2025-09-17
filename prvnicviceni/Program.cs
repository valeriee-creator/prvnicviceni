namespace prvnicviceni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("5" + 5);
            int a = 5;
            int b = 3;
            double vysledek = Math.Pow(a, b); // 5 na třetí
            Console.WriteLine("5^3 = " + vysledek);
            Console.WriteLine($"Mocnina čísla {a} a {b} je {vysledek}");
            var list = new List<string>() { "Pepa", "Karel", "Mirek", "Kryštof" };
            Console.WriteLine($"Seznam jmen: {String.Join(",", list)}");
            Console.WriteLine($"Jméno 4. v pořadí = {list[3]}");
            list.Add("Jirka");
            list.Remove("Karel");
            string jmeno = $"Seznam jmen: {String.Join(",", list)}";
            jmeno = $"seznam jmen: {String.Join(",", list)}";
            Console.WriteLine(jmeno);

            var s1 = new Student("Pepa", "Novák", 20);
            var s2 = new Student("Petr", "Svoboda", 22);
            var s3 = new Student("Mirek", "Novotný", 19); 

            Console.WriteLine(s1.Jmeno);
            Console.WriteLine(s2.Jmeno);
            var liststud = new List<Student>() { s1, s2 };
            liststud.Add(s1);
            liststud.Add(s2);

            foreach (var student in liststud)
            {
                Console.WriteLine($"Jméno: {student.Jmeno}, Příjmení: {student.Prijmeni}, Věk: {student.Vek}");
            }
            var SeznamStudentu = new List<Student>()
            {
                new Student("Odřej", "Lobotom", 25)
                ,new Student("Petr", "Sokol", 21)
                ,new Student("Jana", "Nováková", 19)
                ,new Student("Eva", "Svobodová", 22)
                ,new Student("Karel", "Novotný", 23)
            };
            foreach (var student in SeznamStudentu)
            {
                Console.WriteLine($"Jméno: {student.Jmeno}");
            }
            Console.WriteLine($"Počet Studentů: {SeznamStudentu.Count}");
            var prumer = SeznamStudentu.Average(s => s.Vek);
            Console.WriteLine(s1.Popis());
        }

    }
    public class Student
    {
        public Student() { }
        public string Jmeno;
        public string Prijmeni;
        public int Vek;
        public Student(string jmeno, string prijmeni, int vek)
        {
            this.Jmeno = jmeno;
            this.Prijmeni = prijmeni;
            this.Vek = vek;
        }
        public string Popis()
        {
            return $"Jméno: {Jmeno}, Příjmení: {Prijmeni}, Věk: {Vek}";


        }
        public string JinyZapisPopsis() => $"Jméno: {Jmeno}, Příjmení: {Prijmeni}, Věk: {Vek}";
    }
}
