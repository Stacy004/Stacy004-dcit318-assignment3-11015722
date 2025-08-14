using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CombinedFinanceHealthcareWarehouseSystem
{
    // Transaction Record
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    // Transaction Processor Interface
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

    // Transaction Processors
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction) =>
            Console.WriteLine($"[BankTransfer] Processing {transaction.Category} of {transaction.Amount:C} on {transaction.Date:d} via bank transfer.");
    }

    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction) =>
            Console.WriteLine($"[MobileMoney] Processing {transaction.Category} of {transaction.Amount:C} on {transaction.Date:d} via mobile money.");
    }

    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction) =>
            Console.WriteLine($"[CryptoWallet] Processing {transaction.Category} of {transaction.Amount:C} on {transaction.Date:d} from crypto wallet.");
    }

    // Account Class
    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"[Account] {transaction.Category}: -{transaction.Amount:C}. New Balance: {Balance:C}");
        }
    }

    // Savings Account Class
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance) { }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
                return;
            }
            base.ApplyTransaction(transaction);
        }
    }

    // Finance Application
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            var account = new SavingsAccount("SA-001", 1000m);
            Console.WriteLine($"Account {account.AccountNumber} created with starting balance {account.Balance:C}\n");

            var t1 = new Transaction(1, DateTime.Now, 120.50m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 300m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 250m, "Entertainment");

            ITransactionProcessor p1 = new MobileMoneyProcessor();
            ITransactionProcessor p2 = new BankTransferProcessor();
            ITransactionProcessor p3 = new CryptoWalletProcessor();

            p1.Process(t1);
            p2.Process(t2);
            p3.Process(t3);
            Console.WriteLine();

            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);
            Console.WriteLine();

            _transactions.AddRange(new[] { t1, t2, t3 });

            Console.WriteLine("Transaction Summary:");
            foreach (var tx in _transactions)
                Console.WriteLine($"  #{tx.Id}: {tx.Category} | {tx.Amount:C} | {tx.Date:g}");
        }
    }

    // Repository Class
    public class Repository<T>
    {
        private readonly List<T> items = new();

        public void Add(T item) => items.Add(item);
        public List<T> GetAll() => new(items);
        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
        public bool Remove(Func<T, bool> predicate)
        {
            var toRemove = items.FirstOrDefault(predicate);
            if (toRemove != null)
            {
                items.Remove(toRemove);
                return true;
            }
            return false;
        }
    }

    // Patient Class
    public class Patient
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string Gender { get; }

        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }
    }

    // Prescription Class
    public class Prescription
    {
        public int Id { get; }
        public int PatientId { get; }
        public string MedicationName { get; }
        public DateTime DateIssued { get; }

        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id;
            PatientId = patientId;
            MedicationName = medicationName;
            DateIssued = dateIssued;
        }
    }

    // Health System Application
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();
        private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void Run()
        {
            var p1 = new Patient(1, "Anastasia Doe", 25, "Female");
            var p2 = new Patient(2, "Anas Smith", 45, "Female");

            _patientRepo.Add(p1);
            _patientRepo.Add(p2);

            _prescriptionRepo.Add(new Prescription(1, 1, "Paracetamol", DateTime.Now.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Amoxicillin", DateTime.Now.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Ibuprofen", DateTime.Now.AddDays(-1)));

            PopulatePrescriptionMap();

            PrintPrescriptionsForPatient(1);
            Console.WriteLine();
            PrintPrescriptionsForPatient(2);
        }

        private void PopulatePrescriptionMap()
        {
            _prescriptionMap.Clear();
            foreach (var prescription in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.ContainsKey(prescription.PatientId))
                    _prescriptionMap[prescription.PatientId] = new List<Prescription>();
                _prescriptionMap[prescription.PatientId].Add(prescription);
            }
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId) =>
            _prescriptionMap.ContainsKey(patientId) ? _prescriptionMap[patientId] : new List<Prescription>();

        public void PrintPrescriptionsForPatient(int id)
        {
            var patient = _patientRepo.GetById(p => p.Id == id);
            if (patient == null)
            {
                Console.WriteLine($"Patient with ID {id} not found.");
                return;
            }

            Console.WriteLine($"Prescriptions for {patient.Name} (ID: {id}):");
            var prescriptions = GetPrescriptionsByPatientId(id);
            if (prescriptions.Count == 0)
            {
                Console.WriteLine("  No prescriptions found.");
                return;
            }

            foreach (var prescription in prescriptions)
                Console.WriteLine($"  #{prescription.Id} - {prescription.MedicationName} (Issued: {prescription.DateIssued:d})");
        }
    }

    // Inventory Item Interface
    public interface IInventoryItem
    {
        int Id { get; }
        string Name { get; }
        int Quantity { get; set; }
    }

    // Electronic Item Class
    public class ElectronicItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public string Brand { get; }
        public int WarrantyMonths { get; }

        public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
        {
            Id = id; 
            Name = name; 
            Quantity = quantity; 
            Brand = brand; 
            WarrantyMonths = warrantyMonths;
        }
    }

    // Grocery Item Class
    public class GroceryItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; }

        public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
        {
            Id = id; 
            Name = name; 
            Quantity = quantity; 
            ExpiryDate = expiryDate;
        }
    }

    // Exception Classes
    public class DuplicateItemException : Exception
    {
        public DuplicateItemException(string message) : base(message) { }
    }

    public class ItemNotFoundException : Exception
    {
        public ItemNotFoundException(string message) : base(message) { }
    }

    public class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string message) : base(message) { }
    }

    // Inventory Repository Class
    public class InventoryRepository<T> where T : IInventoryItem
    {
        private readonly Dictionary<int, T> _items = new();

        public void AddItem(T item)
        {
            if (_items.ContainsKey(item.Id)) throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
            _items[item.Id] = item;
        }

        public T GetItemById(int id)
        {
            if (!_items.ContainsKey(id)) throw new ItemNotFoundException($"Item with ID {id} not found.");
            return _items[id];
        }

        public void RemoveItem(int id)
        {
            if (!_items.Remove(id)) throw new ItemNotFoundException($"Item with ID {id} not found.");
        }

        public List<T> GetAllItems() => _items.Values.ToList();

        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0) throw new InvalidQuantityException("Quantity cannot be negative.");
            var item = GetItemById(id);
            item.Quantity = newQuantity;
        }
    }

    // Warehouse Manager Class
    public class WareHouseManager
    {
        private readonly InventoryRepository<ElectronicItem> _electronics = new();
        private readonly InventoryRepository<GroceryItem> _groceries = new();

        public void SeedData()
        {
            _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
            _electronics.AddItem(new ElectronicItem(2, "Smartphone", 20, "Samsung", 12));

            _groceries.AddItem(new GroceryItem(1, "Apples", 50, DateTime.Now.AddDays(10)));
            _groceries.AddItem(new GroceryItem(2, "Milk", 30, DateTime.Now.AddDays(5)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}");
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void Run()
        {
            SeedData();
            Console.WriteLine("Grocery Items:");
            PrintAllItems(_groceries);
            Console.WriteLine("\nElectronic Items:");
            PrintAllItems(_electronics);

            try { _electronics.AddItem(new ElectronicItem(3, "Tablet", 5, "Apple", 12)); }
            catch (DuplicateItemException ex) { Console.WriteLine($"Error: {ex.Message}"); }

            RemoveItemById(_groceries, 99);

            try { _groceries.UpdateQuantity(1, -10); }
            catch (InvalidQuantityException ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }
    }

    // Inventory Item Record
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    // Marker Interface for Logging
    public interface IInventoryEntity
    {
        int Id { get; }
    }

    // Generic Inventory Logger
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private List<T> _log = new List<T>();
        private string _filePath;

        public InventoryLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Add(T item)
        {
            _log.Add(item);
        }

        public List<T> GetAll()
        {
            return _log;
        }

        public void SaveToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_filePath))
                {
                    string json = JsonSerializer.Serialize(_log);
                    writer.Write(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to file: {ex.Message}");
            }
        }

        public void LoadFromFile()
        {
            try
            {
                using (StreamReader reader = new StreamReader(_filePath))
                {
                    string json = reader.ReadToEnd();
                    _log = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading from file: {ex.Message}");
            }
        }
    }

    // Inventory Application
    public class InventoryApp
    {
        private InventoryLogger<InventoryItem> _logger;

        public InventoryApp(string filePath)
        {
            _logger = new InventoryLogger<InventoryItem>(filePath);
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Widget", 10, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Gadget", 20, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Thingamajig", 30, DateTime.Now));
        }

        public void SaveData()
        {
            _logger.SaveToFile();
        }

        public void LoadData()
        {
            _logger.LoadFromFile();
        }

        public void PrintAllItems()
        {
            var items = _logger.GetAll();
            foreach (var item in items)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Date Added: {item.DateAdded}");
            }
        }
    }

    // Main Application Flow
    public static class Program
    {
        public static void Main()
        {
            Console.WriteLine("--- Finance Management System ---\n");
            new FinanceApp().Run();

            Console.WriteLine("\n--- Healthcare System ---\n");
            new HealthSystemApp().Run();

            Console.WriteLine("\n--- Warehouse Inventory Management System ---\n");
            new WareHouseManager().Run();

            Console.WriteLine("\n--- Inventory Management System ---\n");
            string filePath = "inventory.json"; // File path for persistence
            InventoryApp app = new InventoryApp(filePath);

            app.SeedSampleData();
            app.SaveData();

            // Clear memory and simulate a new session
            app = new InventoryApp(filePath);
            app.LoadData();
            app.PrintAllItems();
        }
    }
}
