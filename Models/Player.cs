using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Player_Console_App.Interfaces;

namespace Player_Console_App.Models
{
    //IPlayer interfeysiniz olsun. AddGoal(int goals) oyunçunun vurduğu qolları əlavə edir.
    //ShowStats() oyunçunun adını, mövqeyini, yaşını və qollarını göstərir.
    //TotalGoals() oyunçunun ümumi vurduğu qolları qaytarır.Player classimiz var İPlayer iplemenet edir.
    //Name yalnız constructor vasitəsilə təyin edilə bilər.Sonradan dəyişdirilə bilməz.
    //Position və Age normal property-dir və dəyişdirilə bilər.
    //Goals – private List<int> olaraq saxlanılır.Hər oyun üçün vurulan qollar əlavə olunur.
    //Oyuncuya qol elave etmek metodunu delegate vasitesile yerine yetirin
    public class Player : IPlayer
    {
        List<int> Goals = new List<int>();

        public string Name { get; init; }
        string Position { get; set; }
        int Age { get; set; }
        public Player(string name, string position, int age)
        {
            Name = name;
            Position = position;
            Age = age;
        }
        public void AddGoal(int goal)
        {
            Goals.Add(goal);
        }

        public void ShowStatus()
        {
            foreach (int goal in Goals)
            {
                Console.WriteLine($"Name: {Name}, Age: {Age}, Position: {Position}, Total goals: {goal}");
            }
        }

        public int TotalGoals()
        {
            int total = 0;
            foreach (int goal in Goals)
                total += goal;

            return total;
        }


    }
}
