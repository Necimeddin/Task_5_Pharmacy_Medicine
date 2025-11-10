using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video11_tapsiriq
{
    public class Program
    {
        static void Main(string[] args)
        {
            IPharmacy pharmacy = new Pharmacy();

            pharmacy.AddMedicine(new Medicine("Aspirin", 1.5, 100));
            pharmacy.AddMedicine(new Medicine("Paracetamol", 2.0, 50));
            pharmacy.AddMedicine(new Medicine("Nurofen", 3.5, 30));

            foreach (var item in pharmacy.Medicines)
            {
                Console.WriteLine(item);
            }

            //Eyni dərmanı əlavə edəndə say artır
            pharmacy.AddMedicine(new Medicine("Aspirin", 1.5, 20));

            foreach (var item in pharmacy.Medicines)
            {
                Console.WriteLine(item);
            }

            //axtarış
            var found = pharmacy.FindMedicineByName("Asp");
            foreach (var item in found)
            {
                Console.WriteLine(item);
            }

            //Satış
            Console.WriteLine("\n Satış əməliyyatı");
            pharmacy.Sell("Aspirin", 10);
            pharmacy.Sell("Nurofen", 5);
            pharmacy.Sell("Paracetamol", 100); // kifayət qədər dərman yoxdu

            Console.WriteLine($"\n Ümumi gəlir: {pharmacy.TotalIncome} AZN");

            Console.WriteLine("\n Satışdan sonra qalan dərmanlar");
            foreach (var med in pharmacy.Medicines)
            {
                Console.WriteLine(med);
            }
        }
    }
    public class Medicine
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Count { get; set; }
        public Medicine(string name, double price, int count)
        {
            Name = name;
            Price = price;
            Count = count;
        }
        public override string ToString()
        {
            return $"Ad: {Name} | Qiymət: {Price} AZN | Say: {Count}";
        }
    }
    public interface IPharmacy
    {
        List<Medicine> Medicines { get; set; }
        double TotalIncome { get; }
        void AddMedicine(Medicine medicine);
        List<Medicine> FindMedicineByName(string MedicineName);
        void Sell(string productname, int buyproductcount);
    }
    public class Pharmacy : IPharmacy
    {
        public List<Medicine> Medicines { get; set; }

        private double _totalIncome;

        public double TotalIncome
        {
            get { return _totalIncome; }
        }

        public void AddMedicine(Medicine medicine)
        {
            var existMedicine = Medicines.FirstOrDefault(m => m.Name.Trim().ToLower() == medicine.Name.Trim().ToLower());

            if (existMedicine == null)
            {
                Medicines.Add(medicine);
            }
            else
            {
                existMedicine.Count += medicine.Count;
            }
        }

        public List<Medicine> FindMedicineByName(string MedicineName)
        {
            string nonCapital = MedicineName.Trim().ToLower();
            List<Medicine> searched = Medicines.FindAll(x => x.Name.ToLower().Trim() == nonCapital);
            return searched;
        }

        public void Sell(string productname, int buyproductcount)
        {
            var medicine = Medicines.FirstOrDefault(m => m.Name.Trim().ToLower() == productname.Trim().ToLower());

            if (medicine == null)
            {
                Console.WriteLine(" Bu adda dərman tapılmadı.");
                return;
            }

            if (medicine.Count < buyproductcount)
            {
                Console.WriteLine("Yetərli sayda dərman yoxdur.");
                return;
            }

            // Satış prosesi
            medicine.Count -= buyproductcount;
            _totalIncome += medicine.Price * buyproductcount;

            Console.WriteLine($" {buyproductcount} ədəd {medicine.Name} satıldı. " + $"Qazanc: {medicine.Price * buyproductcount} AZN");
        }
    }
}