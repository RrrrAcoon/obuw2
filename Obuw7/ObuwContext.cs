using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obuw7.Modeli;

namespace Obuw7
{
    public class ObuwContext : DbContext
    {
        public ObuwContext() : base("name=ObuwPodkl") 
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<ObuwContext>());
        }
        public DbSet<EdinicaIzmereniya> EdiniciIzmereniya { get; set; }
        public DbSet<Kategoriya> Kategorii { get; set; }
        public DbSet<Polzovatel> Polzovateli { get; set; }
        public DbSet<Postavchik> Postavchiki { get; set; }
        public DbSet<Proizvoditel> Proizvoditeli { get; set; }
        public DbSet<PunktVidachi> PunktiVidachi { get; set; }
        public DbSet<Rol> Roli { get; set; }
        public DbSet<StatusZakaza> StatusiZakazov { get; set; }
        public DbSet<Tovar> Tovari { get; set; }
        public DbSet<Zakaz> Zakazi { get; set; }
        public DbSet<ZakazTovar> ZakaziTovarov { get; set; }

    }


}
