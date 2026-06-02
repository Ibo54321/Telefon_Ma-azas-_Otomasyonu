using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



public class Telefon
{
    public string Id { get; set; }          // Barkod / Benzersiz Numara
    public string Marka { get; set; }       // Telefonun Markası (Örn: Apple)
    public string Model { get; set; }       // Telefonun Modeli (Örn: iPhone 15)
    public string Hafiza { get; set; }      // Hafıza Kapasitesi (Örn: 128GB)
    public double Fiyat { get; set; }       // Satış Fiyatı
    public int StokAdedi { get; set; }      // Stokta Kaç Adet Var
}