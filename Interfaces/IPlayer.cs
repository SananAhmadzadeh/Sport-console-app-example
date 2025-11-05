using Player_Console_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Player_Console_App.Interfaces
{
    //IPlayer interfeysiniz olsun. AddGoal(int goals) oyunçunun vurduğu qolları əlavə edir.
    //ShowStats() oyunçunun adını, mövqeyini, yaşını və qollarını göstərir.
    //TotalGoals() oyunçunun ümumi vurduğu qolları qaytarır.
    public interface IPlayer
    {
        public void AddGoal(int goal);
        public void ShowStatus();
        public int TotalGoals();
    }
}
