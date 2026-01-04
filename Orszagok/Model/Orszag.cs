using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orszagok.Model
{
    internal class Orszag
    {

        private string _orszagNev;
        private string _orszagAllamforma;
        private string _orszagFovaros;
        private int _lakossag;
        private string _orszagPenznem;
        private int _terulet;
        private string _orszagAutojel;
        private string _orszagFoldrajziHely;

        //public Orszag()
        //{
        //}

        public string OrszagNev { get => _orszagNev; set => _orszagNev = value; }
        public string OrszagAllamforma { get => _orszagAllamforma; set => _orszagAllamforma = value; }
        public string OrszagFovaros { get => _orszagFovaros; set => _orszagFovaros = value; }
        public int Lakossag { get => _lakossag; set => _lakossag = value; }
        public string OrszagPenznem { get => _orszagPenznem; set => _orszagPenznem = value; }
        public int Terulet { get => _terulet; set => _terulet = value; }
        public string OrszagAutojel { get => _orszagAutojel; set => _orszagAutojel = value; }
        public string OrszagFoldrajziHely { get => _orszagFoldrajziHely; set => _orszagFoldrajziHely = value; }

        //public Orszag(string orszagNev, string orszagAllamforma, string orszagFovaros, int lakossag, string orszagPenznem, int terulet, string orszagAutojel, string orszagFoldrajziHely)
        //{
        //    OrszagNev = orszagNev;
        //    OrszagAllamforma = orszagAllamforma;
        //    OrszagFovaros = orszagFovaros;
        //    Lakossag = lakossag;
        //    OrszagPenznem = orszagPenznem;
        //    Terulet = terulet;
        //    OrszagAutojel = orszagAutojel;
        //    OrszagFoldrajziHely = orszagFoldrajziHely;
        //}

        public override string ToString()
        {
            return $"{OrszagNev}, " +
                $"államformája: {OrszagAllamforma} fővárosa: {OrszagFovaros}. Lakosság száma: {Lakossag} területe {Terulet} km2. Egyéb adatok:" +
                $" {OrszagPenznem} (pénznem) ,{OrszagAutojel} (autójel). A földrajzi helyének csoportja:  {OrszagFoldrajziHely}.";
        }


    }
}
