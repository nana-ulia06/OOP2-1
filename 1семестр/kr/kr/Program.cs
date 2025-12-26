using System;
namespace kr
{
    public enum ShopsInCities
    {
        Minsk,
        Grodno,
        Vitebsk,
        Bobruisk,
        Mosty,
        Polotsk
    }
    public class Kontr
    {
        public List<Kontr> Students;
        public int Mark { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public Kontr(int mark, string name, string surname)
        {
            mark = Mark;
            name = Name;
            surname = Surname;
        }
        public override string ToString()
        {
            return $"{Mark}. {Name} {Surname}";
        }
        public void AddStudent()
        {
            Students.Add();
        }
        public void DeleteStudent(Kontr student)
        {
            Students.Remove(student);
        }
        public void DisplayMarks()
        {
            Console.WriteLine("\n");
            foreach (var student in Students)
            {
                Console.WriteLine($"Student: {student.Name} {student.Surname}. Mark: {student.Mark}");
            }
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            ShopsInCities[] cities = (ShopsInCities[])Enum.GetValues(typeof(ShopsInCities));
            foreach (var x in cities)
            {
                Console.WriteLine(x);
            }
            Kontr[] Students = new Kontr[3];

            Students[0] = new Kontr(7, "lala", "kdkme");
            Kontr student2 = new Kontr(4, "kakka", "lew,l,");
            Kontr student3 = new Kontr(8, "jnnf", "wlmfkm");

            Students[0].AddStudent();
            Students[1].AddStudent(student2);
            Students[2].AddStudent(student3);
            foreach (var st in Students)
            {
                Console.WriteLine(st);
            }
        }
    }
}