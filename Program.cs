//نوجا + wrong test two= الحب كله
using oop_Task.Models;
using oop_Task.Services;
using oop_Task.Enums;

class Program
{
    static PMSService service = new PMSService();

    static void Main()
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n======== Clinic System ========");
            Console.ResetColor();

            Console.WriteLine("1. Register Patient");
            Console.WriteLine("2. Update Patient");
            Console.WriteLine("3. Delete Patient");
            Console.WriteLine("4. List All Patients");
            Console.WriteLine("5. Search Patient");
            Console.WriteLine("6. Create Appointment");
            Console.WriteLine("7. Update Appointment Status");
            Console.WriteLine("8. Add Medical Record");
            Console.WriteLine("9. View Patient History");
            Console.WriteLine("10. Exit");

            int choice = ReadInt("Choose: ");

            switch (choice)
            {
                case 1: AddPatient(); break;
                case 2: UpdatePatient(); break;
                case 3: DeletePatient(); break;
                case 4: ListPatients(); break;
                case 5: SearchPatient(); break;
                case 6: AddAppointment(); break;
                case 7: UpdateAppointmentStatus(); break;
                case 8: AddMedicalRecord(); break;
                case 9: ViewHistory(); break;
                case 10: return;
                default: Error("Invalid choice"); break;
            }
        }
    }


    static int ReadInt(string msg)
    {
        int val;
        while (true)
        {
            Console.Write(msg);
            if (int.TryParse(Console.ReadLine(), out val))
                return val;

            Error("Invalid number!");
        }
    }

    static int ReadPositiveInt(string msg)
    {
        int val;
        while (true)
        {
            Console.Write(msg);
            if (int.TryParse(Console.ReadLine(), out val) && val > 0)
                return val;

            Error("Must be positive!");
        }
    }

    static string ReadName(string msg)
    {
        while (true)
        {
            Console.Write(msg);
            var input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) && input.Length >= 2 && input.All(char.IsLetter))
                return input;

            Error("Name must be letters and >=2 chars");
        }
    }

    static string ReadPhone()
    {
        while (true)
        {
            Console.Write("Phone: ");
            var phone = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(phone) && phone.All(char.IsDigit) && phone.Length >= 10)
                return phone;

            Error("Phone must be digits (min 10)");
        }
    }

    static Gender ReadGender()
    {
        while (true)
        {
            Console.Write("Gender (0=Male,1=Female): ");
            if (int.TryParse(Console.ReadLine(), out int g) && Enum.IsDefined(typeof(Gender), g))
                return (Gender)g;

            Error("Invalid gender!");
        }
    }

    static BloodType ReadBloodType()
    {
        while (true)
        {
            Console.Write("Blood Type (0-7): ");
            if (int.TryParse(Console.ReadLine(), out int b) && Enum.IsDefined(typeof(BloodType), b))
                return (BloodType)b;

            Error("Invalid blood type!");
        }
    }


    static void Success(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    static void Error(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor();
    }


    static void AddPatient()
    {
        Patient p = new Patient();

        p.Id = ReadPositiveInt("Id: ");
        p.FirstName = ReadName("First Name: ");
        p.LastName = ReadName("Last Name: ");
        p.Phone = ReadPhone();
        p.Age = ReadPositiveInt("Age: ");

        Console.Write("Address: ");
        p.Address = Console.ReadLine();

        p.Gender = ReadGender();
        p.BloodType = ReadBloodType();

        service.AddPatient(p);
        Success("Patient Added!");
    }

    static void UpdatePatient()
    {
        int id = ReadPositiveInt("Enter Id: ");

        Patient p = new Patient();

        p.FirstName = ReadName("First Name: ");
        p.LastName = ReadName("Last Name: ");
        p.Phone = ReadPhone();
        p.Age = ReadPositiveInt("Age: ");

        Console.Write("Address: ");
        p.Address = Console.ReadLine();

        p.Gender = ReadGender();
        p.BloodType = ReadBloodType();

        service.UpdatePatient(id, p);
        Success("Updated!");
    }

    static void DeletePatient()
    {
        int id = ReadPositiveInt("Enter Id: ");
        service.DeletePatient(id);
        Success("Deleted!");
    }

    static void ListPatients()
    {
        for (int i = 1; i <= 100; i++)
        {
            var p = service.SearchPatient(i);
            if (p != null)
                p.DisplayInfo();
        }
    }

    static void SearchPatient()
    {
        int id = ReadPositiveInt("Enter Id: ");

        var p = service.SearchPatient(id);
        if (p != null)
            p.DisplayInfo();
        else
            Error("Not Found!");
    }


    static void AddAppointment()
    {
        Appointment a = new Appointment();

        a.id = ReadPositiveInt("Id: ");

        int pid = ReadPositiveInt("Patient Id: ");
        a.Patient = service.SearchPatient(pid);

        if (a.Patient == null)
        {
            Error("Patient not found!");
            return;
        }

        int did = ReadPositiveInt("Doctor Id: ");
        a.Doctor = new Doctor { Id = did, FirstName = "Doc" };

        a.Date = DateTime.Now;
        a.Status = AppointmentStatus.Pending;

        service.AddAppointment(a);
        Success("Appointment Added!");
    }

    static void UpdateAppointmentStatus()
    {
        int id = ReadPositiveInt("Appointment Id: ");

        Console.Write("Status (0=Pending,1=Completed,2=Cancelled): ");
        var status = (AppointmentStatus)ReadInt("");

        service.UpdateAppointmentStatus(id, status);
        Success("Updated!");
    }


    static void AddMedicalRecord()
    {
        MedicalRecord m = new MedicalRecord();

        m.id = ReadPositiveInt("Id: ");

        int pid = ReadPositiveInt("Patient Id: ");
        m.Patient = service.SearchPatient(pid);

        if (m.Patient == null)
        {
            Error("Patient not found!");
            return;
        }

        Console.Write("Diagnosis: ");
        m.Diagnosis = Console.ReadLine();

        Console.Write("Prescription: ");
        m.Prescription = Console.ReadLine();

        Console.Write("Notes: ");
        m.Notes = Console.ReadLine();

        m.VisitDate = DateTime.Now;

        service.AddMedicalRecord(m);
        Success("Record Added!");
    }

    static void ViewHistory()
    {
        int id = ReadPositiveInt("Patient Id: ");

        var history = service.GetPatientHistory(id);

        foreach (var r in history)
        {
            Console.WriteLine($"Diagnosis: {r.Diagnosis} | Date: {r.VisitDate}");
        }
    }
}