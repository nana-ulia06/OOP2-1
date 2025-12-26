using System;
using System.Text.RegularExpressions;

namespace lab8
{
    //1
    public delegate void Attack(string message);
    public delegate void Heal(string message);
    public class Game
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public string Weapon { get; set; }
        public Game(string name, int health, string weapon)
        {
            Name = name;
            Health = health;
            Weapon = weapon;
        }
        public event Attack Notify1;
        public virtual void OnAttack(string message)
        {
            Notify1?.Invoke(message);
        }
        public void ToAttack() => Console.WriteLine("На вас напали!!!");
        public void TakeDamage()
        {
            if (Weapon is string weaponString && weaponString == "Knight")
                Health -= 10;
            else if (Weapon is string weaponStr && weaponStr == "Excalibur")
                Health -= 20;
            else
                Health -= 15;
            Console.WriteLine($"{Name} получил урон! Текущее здоровье: {Health}");
        }
        public event Heal Notify2;
        public virtual void OnHeal(string message)
        {
            Notify2?.Invoke(message);
        }
        public void ToHeal() => Console.WriteLine("Вас вылечили!!!");
        public void Heal()
        {
            Health += 15;
            Console.WriteLine($"{Name} был вылечен! Текущее здоровье: {Health}");
        }
        public void OnNotify(string message)
        {
            Console.WriteLine(message);
        }
    }

    //2
    public class WorkWithStr
    {
        public string Str;
        public WorkWithStr(string str)
        {
            this.Str = str;
            Console.WriteLine("\nOperations with strokes:");
        }
        public void Unite(string str1, string str2, Action<string, string> fullStr) => fullStr(str1, str2);
        public void UniteStrokes(string str3, string str4) => Console.WriteLine($"{str3} + {str4} = {str3 + str4}");
        public void UpperLetters(string str) => Console.WriteLine(str.ToUpper());
        public void DeleteSpace(string str) => Console.WriteLine(str.Replace(" ", ""));
        public bool CompareStr(string str1, string str2)
        {
            int result = str1.CompareTo(str2);
            if (result == 0)
            {
                Console.WriteLine("равны");
                return true;
            }
            else
            { 
                Console.WriteLine("не равны");
                return false;
            }
        }
        public bool ContainsSubstr(string inputStr)
        {
            if (inputStr.Contains("Belarus"))
            {
                Console.WriteLine($"строка содержит заданную подстроку *{inputStr}*");
                return true;
            }
            else
            {
                Console.WriteLine("строка не содержит заданную подстроку");
                return false;
            }
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            //1
            Game game1 = new Game("Lorry123", 100, "Knight");
            Game game2 = new Game("NanaUlia1508", 100, "Excalibur");
            Game game3 = new Game("Lisa", 100, "MagicOfAir");

            void DisplayMessage(string message) => Console.WriteLine(message);

            game1.ToAttack();
            game1.Notify1 += DisplayMessage;
            game1.TakeDamage();

            game2.Notify1 += DisplayMessage;
            game2.TakeDamage();

            game3.Notify1 += DisplayMessage;
            game3.TakeDamage();

            Console.WriteLine();

            game1.ToHeal();
            game1.Notify2 += DisplayMessage;
            game1.Heal();

            game2.Notify2 += DisplayMessage;
            game2.Heal();

            game3.Notify2 += DisplayMessage;
            game3.Heal();

            Console.WriteLine();

            Console.WriteLine($"{game1.Name}'s health: {game1.Health}");
            Console.WriteLine($"{game2.Name}'s health: {game2.Health}");
            Console.WriteLine($"{game3.Name}'s health: {game3.Health}");

            //2
            WorkWithStr workWithStr = new WorkWithStr("");
            string stroke1 = "Hello, World!!!";
            string stroke2 = "I love Belarus!";
            string stroke3 = "Привет, как дела, друг? Сегодня отличный день, не правда ли?! " +
                "У нас много планов, встреч и сюрпризов, которые тебя порадуют!";

            Action<string, string> unite = workWithStr.UniteStrokes;
            Action<string> upLet = workWithStr.UpperLetters;
            Action<string> delSpace = workWithStr.DeleteSpace;
            Func<string, string, bool> compareStrokes = workWithStr.CompareStr;
            Predicate<string> containsSubstr = workWithStr.ContainsSubstr;

            unite(stroke1, stroke2);
            upLet(stroke1);
            delSpace(stroke2);
            compareStrokes(stroke2, stroke3);
            containsSubstr(stroke2);
        }
    }
}