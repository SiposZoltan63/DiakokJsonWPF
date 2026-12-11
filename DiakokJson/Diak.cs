using System;
using System.Collections.Generic;
using System.Text;

namespace DiakokJson
{
    public class Nev
    {
        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }
        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;
        }
    }
    public class Diak
    {
        //{
        //"név": { "keresztnév": "Anna", "vezetéknév": "Nagy" },
        //"telefonszám": "+36301234567",
        //"emailcím": "anna.nagy@example.com",
        //"zsebpénz": 5000,
        //"telefonTípus": "android"
        //},
        public string nev { get; set; }
        public string telefonszam { get; set; }
        public string emailcim { get; set; }
        public int zsebpenz { get; set; }
        public string telefonTipus { get; set; }
        public Diak(string nev, string telefonszam, string emailcim, int zsebpenz, string telefonTipus)
        {
            this.nev = nev;
            this.telefonszam = telefonszam;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.telefonTipus = telefonTipus;
        }
    }
}
