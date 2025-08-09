using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthcareSystem
{
   
    public class Repository<T> where T : class
    {
        private readonly List<T> _items = new();

        
        public void Add(T item) => _items.Add(item);

        
        public List<T> GetAll() => new List<T>(_items);

        
        public T? GetById(Func<T, bool> predicate) => _items.FirstOrDefault(predicate);

               public bool Remove(Func<T, bool> predicate)
        {
            var item = _items.FirstOrDefault(predicate);
            if (item == null) return false;
            return _items.Remove(item);
        }
    }

    
    public class Patient
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string Gender { get; }

        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Age = age;
            Gender = gender ?? throw new ArgumentNullException(nameof(gender));
        }

        public override string ToString() => $"Patient[{Id}] {Name}, {Age}y, {Gender}";
    }

   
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
            MedicationName = medicationName ?? throw new ArgumentNullException(nameof(medicationName));
            DateIssued = dateIssued;
        }

        public override string ToString() => $"Rx[{Id}] for Patient[{PatientId}] — {MedicationName} on {DateIssued:d}";
    }

    
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();
        private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
          
            _patientRepo.Add(new Patient(1, "Adwoa Mensah", 34, "Female"));
            _patientRepo.Add(new Patient(2, "Kwame Asante", 45, "Male"));
            _patientRepo.Add(new Patient(3, "Ama Owusu", 19, "Female"));

            
            _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin 500mg", new DateTime(2025, 1, 12)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Paracetamol 500mg", new DateTime(2025, 2, 3)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Metformin 850mg", new DateTime(2025, 3, 15)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Ibuprofen 200mg", new DateTime(2025, 4, 2)));
            _prescriptionRepo.Add(new Prescription(5, 2, "Amlodipine 5mg", new DateTime(2025, 4, 20)));
        }

        
        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();

            var allPrescriptions = _prescriptionRepo.GetAll();
            foreach (var rx in allPrescriptions)
            {
                if (!_prescriptionMap.ContainsKey(rx.PatientId))
                    _prescriptionMap[rx.PatientId] = new List<Prescription>();

                _prescriptionMap[rx.PatientId].Add(rx);
            }
        }

        
        public void PrintAllPatients()
        {
            Console.WriteLine("=== Patients ===");
            var patients = _patientRepo.GetAll();
            if (!patients.Any())
            {
                Console.WriteLine("No patients found.");
                return;
            }

            foreach (var p in patients)
                Console.WriteLine(p);
        }

        
        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list)
                ? new List<Prescription>(list) 
                : new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int patientId)
        {
            var patient = _patientRepo.GetById(p => GetPatientId(p) == patientId);
            if (patient == null)
            {
                Console.WriteLine($"Patient with id {patientId} not found.");
                return;
            }

            Console.WriteLine($"\nPrescriptions for {patient.Name} (ID: {patientId}):");
            var prescriptions = GetPrescriptionsByPatientId(patientId);
            if (!prescriptions.Any())
            {
                Console.WriteLine("No prescriptions found for this patient.");
                return;
            }

            foreach (var rx in prescriptions)
                Console.WriteLine(rx);
        }

       
        private static int GetPatientId(Patient patient) => patient.Id;

       
        public void Run()
        {
            SeedData();
            BuildPrescriptionMap();

            PrintAllPatients();

           
            Console.WriteLine("\nEnter a patient id to view prescriptions (e.g., 1):");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid id entry. Showing prescriptions for patient id 1 by default.\n");
                id = 1;
            }

            PrintPrescriptionsForPatient(id);
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var app = new HealthSystemApp();
            app.Run();
        }
    }
}
