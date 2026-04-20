using System;
using System.Collections.Generic;
using System.Text;

namespace Ispit.Model;

public class Ucenik
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public DateTime DatumRodjenja { get; set; }
    public double Prosjek {  get; set; }


    public int Starost()
    {
        DateTime danas = DateTime.Today;

        int godine = danas.Year - DatumRodjenja.Year;

        if (danas.Month < DatumRodjenja.Month)
        {
            godine--;
        }
        else if (danas.Month == DatumRodjenja.Month)
        {
            if (danas.Day < DatumRodjenja.Day)
            {
                godine--;
            }
        }

        return godine;
    }


    public string IspisProsjeka()
    {
        if (Prosjek >= 1 && Prosjek <= 1.49)
            return "nedovoljan";

        else if (Prosjek >= 1.50 && Prosjek <= 2.49)
            return "dovoljan";

        else if (Prosjek >= 2.50 && Prosjek <= 3.49)
            return "dobar";

        else if (Prosjek >= 3.50 && Prosjek <= 4.49)
            return "vrlo dobar";

        else if (Prosjek >= 4.50 && Prosjek <= 5.00)
            return "odličan";

        else
            return "neispravan unos";
    }
}
