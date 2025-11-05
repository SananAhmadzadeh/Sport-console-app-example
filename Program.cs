//IPlayer interfeysiniz olsun. AddGoal(int goals) oyunçunun vurduğu qolları əlavə edir.
//ShowStats() oyunçunun adını, mövqeyini, yaşını və qollarını göstərir.
//TotalGoals() oyunçunun ümumi vurduğu qolları qaytarır.Player classimiz var İPlayer iplemenet edir.
//Name yalnız constructor vasitəsilə təyin edilə bilər.Sonradan dəyişdirilə bilməz.
//Position və Age normal property-dir və dəyişdirilə bilər.
//Goals – private List<int> olaraq saxlanılır.Hər oyun üçün vurulan qollar əlavə olunur.
//Oyuncuya qol elave etmek metodunu delegate vasitesile yerine yetirin

using Player_Console_App.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        Player player = new("Sanan", "Mudafiye", 26);
        GoalDelegate GoalDelegate = player.AddGoal;
        GoalDelegate.Invoke(10);
        player.ShowStatus();
        Console.WriteLine(player.TotalGoals());
    }
}

public delegate void GoalDelegate(int goal);
