/* namespace ClinicApp;

public class Program
{
    public static void Main()
    {
        Patient p1 = new Patient(
            "Іван",
            "Петренко",
            new DateTime(1985, 5, 15),
            "A+",
            "0501234567");

        Patient p2 = new Patient(
            "Олена",
            "Коваль",
            new DateTime(1993, 8, 20),
            "B-",
            "0672345678");

        Patient p3 = new Patient(
            "Максим",
            "Бойко",
            new DateTime(2009, 10, 1),
            "O+",
            "0933456789");

        Patient p4 = new Patient();

        Patient p5 = new Patient(
            "Марія",
            "Ткач");

        Console.WriteLine(p1);
        Console.WriteLine(p2);
        Console.WriteLine(p3);
        Console.WriteLine(p4);
        Console.WriteLine(p5);
    }
}
namespace ClinicApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor doctor1 = new Doctor(
                "Олег",
                "Сидоренко",
                "Кардіологія",
                "LIC-001",
                "+380501111111");

            Doctor doctor2 = new Doctor(
                "Наталія",
                "Мороз",
                "Неврологія",
                "LIC-002",
                "+380502222222");

            Doctor doctor3 = new Doctor(
                "Андрій",
                "Власенко",
                "Педіатрія",
                "LIC-003",
                "+380503333333");

            Doctor doctor4 = new Doctor(
                "Ірина",
                "Коваль",
                "Дерматологія",
                "LIC-004",
                "+380504444444");

            doctor2.WorkStartHour = 10;
            doctor2.WorkEndHour = 19;

            doctor3.WorkStartHour = 7;
            doctor3.WorkEndHour = 15;

            Console.WriteLine(doctor1);
            Console.WriteLine(doctor2);
            Console.WriteLine(doctor3);
            Console.WriteLine(doctor4);

            Console.WriteLine();

            Console.WriteLine("Доступні зараз:");

            Doctor[] doctors =
            {
                doctor1,
                doctor2,
                doctor3,
                doctor4
            };

            for (int i = 0; i < doctors.Length; i++)
            {
                if (doctors[i].IsAvailableNow)
                {
                    Console.WriteLine(doctors[i].FullName);
                }
            }

            Console.WriteLine();
        }
    }
}
using System.Text;
namespace ClinicApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        PatientManager manager = new PatientManager();

        manager.Add(new Patient(
            "Іван",
            "Петренко",
            new DateTime(1985, 5, 10),
            "A(II)",
            "0501111111"));

        manager.Add(new Patient(
            "Олена",
            "Коваль",
            new DateTime(1992, 8, 15),
            "B(III)",
            "0502222222"));

        manager.Add(new Patient(
            "Максим",
            "Бойко",
            new DateTime(2010, 3, 12),
            "O(I)",
            "0503333333"));

        manager.Add(new Patient(
            "Марія",
            "Ткач",
            new DateTime(1999, 11, 20),
            "AB(IV)",
            "0504444444"));

        PatientsMenu(manager);
    }

    static void PatientsMenu(PatientManager manager)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Пацієнти ===");
            Console.WriteLine("1 - Показати всіх");
            Console.WriteLine("2 - Додати");
            Console.WriteLine("3 - Знайти за ім'ям");
            Console.WriteLine("4 - Видалити");
            Console.WriteLine("5 - Статистика");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();
            Console.WriteLine("Введено: " + choice);

            switch (choice)
            {
                case "1":
                    manager.DisplayAll();
                    break;

                case "2":
                    AddPatient(manager);
                    break;

                case "3":
                    FindPatient(manager);
                    break;

                case "4":
                    RemovePatient(manager);
                    break;

                case "5":
                    manager.DisplayStats();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    static void AddPatient(PatientManager manager)
    {
        Console.Write("Ім'я: ");
        string firstName = Console.ReadLine();

        Console.Write("Прізвище: ");
        string lastName = Console.ReadLine();

        Console.Write("Рік народження: ");
        int year = int.Parse(Console.ReadLine());

        Console.Write("Місяць народження: ");
        int month = int.Parse(Console.ReadLine());

        Console.Write("День народження: ");
        int day = int.Parse(Console.ReadLine());

        Console.Write("Група крові: ");
        string bloodType = Console.ReadLine();

        Console.Write("Телефон: ");
        string phone = Console.ReadLine();

        Patient patient = new Patient(
            firstName,
            lastName,
            new DateTime(year, month, day),
            bloodType,
            phone);

        manager.Add(patient);
    }

    static void FindPatient(PatientManager manager)
    {
        Console.Write("Введіть ім'я або прізвище: ");
        string search = Console.ReadLine();

        Patient[] patients = manager.FindByName(search);

        Console.WriteLine();

        if (patients.Length == 0)
        {
            Console.WriteLine("Нічого не знайдено.");
            return;
        }

        Console.WriteLine("Знайдено:");

        for (int i = 0; i < patients.Length; i++)
        {
            Console.WriteLine(patients[i]);
        }
    }

    static void RemovePatient(PatientManager manager)
    {
        Console.Write("Введіть ID пацієнта: ");
        int id = int.Parse(Console.ReadLine());

        bool removed = manager.Remove(id);

        if (removed)
        {
            Console.WriteLine("Пацієнта видалено.");
        }
        else
        {
            Console.WriteLine("Пацієнта не знайдено.");
        }
    }
}
namespace ClinicApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        DoctorManager doctorManager = new DoctorManager();

        doctorManager.Add(
    new Doctor(
        "Олег",
        "Сидоренко",
        "Кардіологія",
        "LIC-001",
        "+380501111111"));

        doctorManager.Add(
            new Doctor(
                "Наталія",
                "Мороз",
                "Неврологія",
                "LIC-002",
                "+380502222222"));

        doctorManager.Add(
            new Doctor(
                "Андрій",
                "Власенко",
                "Педіатрія",
                "LIC-003",
                "+380503333333"));

        DoctorsMenu(doctorManager);
    }

    static void DoctorsMenu(DoctorManager manager)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Лікарі ===");
            Console.WriteLine("1 - Показати всіх");
            Console.WriteLine("2 - Додати");
            Console.WriteLine("3 - Знайти за спеціальністю");
            Console.WriteLine("4 - Видалити");
            Console.WriteLine("5 - Статистика");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    manager.DisplayAll();
                    break;

                case "2":
                    AddDoctor(manager);
                    break;

                case "3":
                    FindDoctor(manager);
                    break;

                case "4":
                    RemoveDoctor(manager);
                    break;

                case "5":
                    manager.DisplayStats();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    static void AddDoctor(DoctorManager manager)
    {
        Console.Write("Ім'я: ");
        string firstName = Console.ReadLine();

        Console.Write("Прізвище: ");
        string lastName = Console.ReadLine();

        Console.Write("Спеціальність: ");
        string speciality = Console.ReadLine();

        Console.Write("Номер ліцензії: ");
        string licenseNumber = Console.ReadLine();

        Console.Write("Телефон: ");
        string phone = Console.ReadLine();

        Doctor doctor = new Doctor(
            firstName,
            lastName,
            speciality,
            licenseNumber,
            phone);

        manager.Add(doctor);
    }

    static void FindDoctor(DoctorManager manager)
    {
        Console.Write("Введіть спеціальність: ");
        string speciality = Console.ReadLine();

        Doctor[] doctors =
            manager.FindBySpeciality(speciality);

        Console.WriteLine();

        if (doctors.Length == 0)
        {
            Console.WriteLine("Нічого не знайдено.");
            return;
        }

        Console.WriteLine("Знайдено:");

        for (int i = 0; i < doctors.Length; i++)
        {
            Console.WriteLine(doctors[i]);
        }
    }

    static void RemoveDoctor(DoctorManager manager)
    {
        Console.Write("Введіть ID лікаря: ");
        int id = int.Parse(Console.ReadLine());

        bool removed = manager.Remove(id);

        if (removed)
        {
            Console.WriteLine("Лікаря видалено.");
        }
        else
        {
            Console.WriteLine("Лікаря не знайдено.");
        }
    }
}
namespace ClinicApp;

internal class Program
{
    static void Main(string[] args)
    {
        Appointment appointment1 =
            new Appointment(
                1,
                1,
                new DateTime(2026, 5, 9, 10, 0, 0));

        Appointment appointment2 =
            new Appointment(
                2,
                2,
                new DateTime(2026, 5, 9, 11, 0, 0),
                45);

        Appointment appointment3 =
            new Appointment(
                3,
                3,
                new DateTime(2026, 5, 10, 9, 0, 0),
                20);

        Console.WriteLine(appointment1);
        Console.WriteLine(appointment2);
        Console.WriteLine(appointment3);

        Console.WriteLine();
        Console.WriteLine("// Після Cancel та Complete:");

        appointment1.Cancel("Пацієнт не зміг прийти");
        appointment2.Complete();

        Console.WriteLine(appointment1);
        Console.WriteLine(appointment2);
    }
}
namespace ClinicApp;

internal class Program
{
    static void Main(string[] args)
    {
        PatientManager patientManager = new PatientManager();

        patientManager.Add(new Patient(
            "Іван",
            "Петренко",
            new DateTime(1985, 5, 10),
            "A(II)",
            "0501111111"));

        patientManager.Add(new Patient(
            "Олена",
            "Коваль",
            new DateTime(1992, 8, 15),
            "B(III)",
            "0502222222"));

        patientManager.Add(new Patient(
            "Максим",
            "Бойко",
            new DateTime(2010, 3, 12),
            "O(I)",
            "0503333333"));

        DoctorManager doctorManager = new DoctorManager();

        Doctor doctor1 = new Doctor(
            "Олег",
            "Сидоренко",
            "Кардіологія",
            "LIC-001",
            "+380501111111");

        Doctor doctor2 = new Doctor(
            "Наталія",
            "Мороз",
            "Неврологія",
            "LIC-002",
            "+380502222222");

        Doctor doctor3 = new Doctor(
            "Андрій",
            "Власенко",
            "Педіатрія",
            "LIC-003",
            "+380503333333");

        doctor2.WorkStartHour = 10;
        doctor2.WorkEndHour = 19;

        doctor3.WorkStartHour = 7;
        doctor3.WorkEndHour = 15;

        doctorManager.Add(doctor1);
        doctorManager.Add(doctor2);
        doctorManager.Add(doctor3);

        AppointmentManager appointmentManager =
            new AppointmentManager(
                patientManager,
                doctorManager);

        appointmentManager.Book(
            1,
            1,
            new DateTime(2027, 5, 9, 10, 0, 0));

        appointmentManager.Book(
            2,
            2,
            new DateTime(2027, 5, 9, 11, 0, 0),
            45);

        appointmentManager.Book(
            3,
            3,
            new DateTime(2027, 5, 10, 9, 0, 0),
            20);

        appointmentManager.Book(
            99,
            1,
            new DateTime(2027, 5, 9, 12, 0, 0));

        Console.WriteLine();
        Console.WriteLine("Майбутні записи:");

        appointmentManager.DisplayList(
            appointmentManager.GetUpcoming());

        Console.WriteLine();

        if (appointmentManager.Cancel(
                1,
                "Пацієнт не зміг прийти"))
        {
            Console.WriteLine("Запис [1] скасовано.");
        }

        Console.WriteLine();
        Console.WriteLine("Записи пацієнта #2:");

        appointmentManager.DisplayList(
            appointmentManager.GetByPatient(2));
    }
}
namespace ClinicApp;

internal class Program
{
    static void Main(string[] args)
    {
        GrowablePatientManager manager =
            new GrowablePatientManager();

        Console.WriteLine(
            "=== Тест GrowablePatientManager ===");

        Console.WriteLine(
            "Додаємо пацієнтів одного за одним...");

        for (int i = 1; i <= 20; i++)
        {
            Patient patient =
                new Patient(
                    "Тест",
                    "Пацієнт" + i,
                    new DateTime(2000, 1, 1),
                    "A(II)",
                    "0500000000");

            manager.Add(patient);

            Console.WriteLine(
                "  Додано [" +
                patient.Id +
                "]. Розмір: " +
                manager.Count +
                " / " +
                manager.Capacity);
        }

        Console.WriteLine();
        Console.WriteLine("Тест пошуку:");

        Patient? found =
            manager.FindById(10);

        if (found != null)
        {
            Console.WriteLine(
                "  FindById(10) → " +
                found.FullName);
        }

        Patient? missing =
            manager.FindById(99);

        if (missing == null)
        {
            Console.WriteLine(
                "  FindById(99) → не знайдено");
        }

        Console.WriteLine();
        Console.WriteLine("Порівняння:");

        Console.WriteLine(
            "  PatientManager:         100 місць (фіксовано)");

        Console.WriteLine(
            "  GrowablePatientManager:  " +
            manager.Capacity +
            " місця (зросте при потребі)");
    }
}*/
using ClinicApp.Models;
using ClinicApp.Managers;
using ClinicApp.Enums;
using ClinicApp.Utils;
using System.Globalization;
using ClinicApp.Interfaces;
using ClinicApp.Comparators;
using ClinicApp.Events;
using ClinicApp.Extensions;

namespace ClinicApp;

internal class Program
{
    private static void OnAppointmentBookedConsole(
    object? sender,
    AppointmentEventArgs e)
    {
        Console.WriteLine(
            $"[EVENT] Запис #{e.AppointmentId} створено: пацієнт #{e.PatientId} -> лікар #{e.DoctorId}");
    }

    static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Clinic clinic = new Clinic("Медична клініка");

        clinic.Appointments.AppointmentBooked += OnAppointmentBookedConsole;

        try
        {
            clinic.Patients.Add(
                new Patient("Іван", "Петренко", new DateTime(1985, 5, 10), BloodType.APositive, "0501111111"));
        }
        catch (Exception ex)
        {
            clinic.Logger.LogWarning(ex.Message);
            Console.WriteLine("Помилка: " + ex.Message);
        }

        try
        {
            clinic.Doctors.Add(new Doctor("Олег", "Сидоренко", Speciality.Cardiology, "LIC-001", "0501111111"));
            clinic.Logger.LogInfo("Додано лікаря: Олег Сидоренко");
        }
        catch (Exception ex)
        {
            clinic.Logger.LogWarning(ex.Message);
            Console.WriteLine("Помилка: " + ex.Message);
        }

        try
        {
            clinic.MedicalRecords.Add(new Diagnosis(
                1, 1, DateTime.Now.AddDays(-20), "J00", "ГРВІ (Хронічне)", true
            ));

            clinic.MedicalRecords.Add(new LabResult(
                1, 1, DateTime.Now.AddDays(-5), "Глюкоза", 5.5, "ммоль/л", "3.9-6.1", true
            ));

            clinic.MedicalRecords.Add(new Prescription(
                1, 1, DateTime.Now.AddDays(-2), "Парацетамол", "500мг", 5, "Після їжі"
            ));
        }
        catch (Exception ex)
        {
            clinic.Logger.LogWarning(ex.Message);
            Console.WriteLine("Помилка додавання початкових записів: " + ex.Message);
        }

    clinic.Appointments.Book(
        1,
        1,
        DateTime.Now.AddDays(1));


        clinic.Appointments.BookUrgent(
        1,
        1,
        DateTime.Now.AddHours(2),
        "Біль у грудях");


        clinic.Appointments.BookSpecialist(
        1,
        1,
        DateTime.Now.AddDays(2),
        "Кардіологія");


        if (clinic.Session.Exists())
        {
            Console.Write("Знайдено збережену сесію. Завантажити? (y/n): ");

            if (Console.ReadLine()?.ToLower() == "y")
            {
                int loaded = clinic.Session.Load(clinic);
                Console.WriteLine($"Завантажено {loaded} пацієнтів.");
            }
        }


        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Головне меню ===");
            Console.WriteLine("1. Пацієнти - керування пацієнтами клініки");
            Console.WriteLine("2. Лікарі - розклад та спеціальності");
            Console.WriteLine("3. Записи - бронювання та статус прийомів");
            Console.WriteLine("4. Медична картка - діагнози, аналізи, рецепти");
            Console.WriteLine("5. Рахунки - оплата, борги та фінанси");
            Console.WriteLine("6. Черга - очікування пацієнтів");
            Console.WriteLine("7. Звіт - загальна статистика");
            Console.WriteLine("8. Аналітика");
            Console.WriteLine("9. Плани лікування - рефлексія, атрибути");
            Console.WriteLine("10. Файли");
            Console.WriteLine("11. Звіти");
            Console.WriteLine("12. Фільтри - Func, Action, Pipeline");
            Console.WriteLine("0. Вихід");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    PatientsMenu(clinic);
                    break;
                case "2":
                    DoctorsMenu(clinic);
                    break;
                case "3":
                    AppointmentsMenu(clinic);
                    break;
                case "4":
                    MedicalRecordsMenu(clinic);
                    break;
                case "5":
                    BillingMenu(clinic);
                    break;
                case "6":
                    WaitingRoomMenu(clinic);
                    break;
                case "7":
                    clinic.GenerateReport();
                    break;
                case "8":
                    AnalyticsMenu(clinic);
                    break;
                case "9":
                    TreatmentPlansMenu(clinic);
                    break;
                case "10":
                    FilesMenu(clinic);
                    break;
                case "11":
                    ReportsMenu(clinic);
                    break;
                case "12":
                    FunctionalMenu(clinic);
                    break;
                case "0":

                    Console.Write("Зберегти сесію? (y/n): ");

                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        clinic.Session.Save(clinic);
                        Console.WriteLine("Сесію збережено.");
                    }

                    clinic.Tracker.PrintSummary();
                    clinic.Tracker.SaveSummary();

                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    static void BillingMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню рахунків ===");
            Console.WriteLine("1. Борги пацієнта");
            Console.WriteLine("2. Всі неоплачені записи");
            Console.WriteLine("3. Оплатити запис");
            Console.WriteLine("4. Загальний борг клініки");
            Console.WriteLine("0. Назад");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("ID пацієнта: ");
                    if (int.TryParse(Console.ReadLine(), out int patId))
                    {
                        IPayable[] items = clinic.Billing.GetUnpaidByPatient(patId);

                        clinic.Billing.DisplayUnpaid(items);

                        decimal debt =
                            clinic.Billing.GetPatientDebt(patId);

                        Console.WriteLine(
                            "Борг пацієнта: " +
                            debt.ToString("F2") +
                            " грн");
                    }
                    break;
                case "2":
                    IPayable[] unpaid = clinic.Billing.GetAllUnpaid();
                    clinic.Billing.DisplayUnpaid(unpaid);
                    break;

                case "3":
                    Console.Write("ID запису для оплати: ");
                    if (int.TryParse(Console.ReadLine(), out int appId))
                    {
                        bool success = clinic.Billing.PayAppointment(appId);

                        if (success)
                        {
                            Console.WriteLine("Успішно оплачено!");
                        }
                        else
                        {
                            clinic.Logger.LogWarning(
                                "Не вдалося оплатити запис #" +
                                appId);

                            Console.WriteLine(
                                "Не вдалося оплатити: запис не знайдено, вже оплачено або скасовано.");
                        }
                    }
                    break;

                case "4":
                    decimal totalDebt = clinic.Billing.GetTotalDebt();
                    Console.WriteLine("Загальний борг клініки: " + totalDebt.ToString("F2") + " грн");
                    break;

                case "0":
                    return;
            }
        }
    }

    static void DoctorsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню лікарів ===");
            Console.WriteLine("5. Вільні години лікаря");
            Console.WriteLine("0. Назад");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "5":
                    Console.Write("ID лікаря: ");
                    if (int.TryParse(Console.ReadLine(), out int docId))
                    {
                        Doctor? doc = clinic.Doctors.FindById(docId);
                        if (doc != null)
                        {
                            ISchedulable schedulable = doc;

                            Console.Write("Дата (dd.MM.yyyy): ");
                            string dateStr = Console.ReadLine();

                            if (DateTime.TryParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                            {
                                Console.Write("Кількість слотів: ");
                                if (int.TryParse(Console.ReadLine(), out int slotsCount))
                                {
                                    try
                                    {
                                        DateTime[] slots = schedulable.GetAvailableSlots(date, slotsCount);
                                        Console.WriteLine("Вільні години:");
                                        for (int i = 0; i < slots.Length; i++)
                                        {
                                            Console.WriteLine(" - " + slots[i].ToString("HH:mm"));
                                        }
                                    }
                                    catch (ArgumentOutOfRangeException ex)
                                    {
                                        Console.WriteLine("Помилка: " + ex.Message);
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Некоректний формат дати.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Лікаря не знайдено");
                        }
                    }
                    break;

                case "0":
                    return;
            }
        }
    }

    static void AppointmentsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню записів ===");
            Console.WriteLine("8. Скасувати всі записи пацієнта");
            Console.WriteLine("9. За типом прийому");
            Console.WriteLine("0. Назад");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "8":
                    Console.Write("ID пацієнта: ");
                    if (int.TryParse(Console.ReadLine(), out int patId))
                    {
                        Appointment[] appts = clinic.Appointments.GetByPatient(patId);
                        ICancellable[] cancellables = new ICancellable[appts.Length];

                        for (int i = 0; i < appts.Length; i++)
                        {
                            cancellables[i] = appts[i];
                        }

                        Console.Write("Причина скасування: ");
                        string reason = Console.ReadLine();

                        int count = clinic.Appointments.CancelAll(cancellables, reason);
                    }
                    break;

                case "9":

                    Console.WriteLine("1. Термінові");
                    Console.WriteLine("2. Консультації спеціаліста");
                    Console.WriteLine("3. Звичайні");

                    string? typeChoice =
                        Console.ReadLine();

                    if (typeChoice == "1")
                    {
                        clinic.Appointments.DisplayList(
                            clinic.Appointments.GetUrgent());
                    }
                    else if (typeChoice == "2")
                    {
                        clinic.Appointments.DisplayList(
                            clinic.Appointments.GetSpecialist());
                    }
                    else if (typeChoice == "3")
                    {
                        clinic.Appointments.DisplayList(
                            clinic.Appointments.GetRegular());
                    }

                    break;

                case "0":
                    return;
            }
        }
    }

    static void MedicalRecordsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню медичної картки ===");
            Console.WriteLine("1. Картка пацієнта (Summary)");
            Console.WriteLine("2. Усі записи пацієнта");
            Console.WriteLine("3. Додати діагноз");
            Console.WriteLine("4. Додати аналіз");
            Console.WriteLine("5. Додати рецепт");
            Console.WriteLine("6. Записи лікаря");
            Console.WriteLine("0. Назад");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowPatientSummary(clinic);
                    break;
                case "2":
                    ShowPatientRecords(clinic);
                    break;
                case "3":
                    AddDiagnosisStub(clinic);
                    break;
                case "4":
                    AddLabResultStub(clinic);
                    break;
                case "5":
                    AddPrescriptionStub(clinic);
                    break;
                case "6":
                    ShowDoctorRecords(clinic);
                    break;
                case "0":
                    return;
            }
        }
    }

    static void WaitingRoomMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Черга ===");
            Console.WriteLine("1. Додати пацієнта до черги");
            Console.WriteLine("2. Прийняти першого");
            Console.WriteLine("3. Хто перший?");
            Console.WriteLine("4. Переглянути всю чергу");
            Console.WriteLine("0. Назад");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("ID пацієнта: ");

                    if (int.TryParse(Console.ReadLine(), out int patientId))
                    {
                        Patient? patient =
                            clinic.Patients.FindById(patientId);

                        if (patient == null)
                        {
                            Console.WriteLine("Пацієнта не знайдено.");
                        }
                        else
                        {
                            clinic.WaitingRoom.Enqueue(patient);

                            Console.WriteLine(
                                "Пацієнта додано до черги.");
                            clinic.Logger.LogInfo("Додано до черги: " + patient.FullName);
                        }
                    }
                    break;

                case "2":
                    try
                    {
                        Patient patient =
                            clinic.WaitingRoom.Dequeue();

                        Console.WriteLine(
                            "Прийнято: " +
                            patient.FullName +
                            ". У черзі лишилось: " +
                            clinic.WaitingRoom.Count);
                        clinic.Logger.LogInfo("Прийнято пацієнта з черги: " + patient.FullName);
                    }
                    catch (InvalidOperationException ex)
                    {
                        clinic.Logger.LogWarning(ex.Message);
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "3":
                    try
                    {
                        Patient patient =
                            clinic.WaitingRoom.Peek();

                        Console.WriteLine(
                            "Перший у черзі: " +
                            patient.FullName);
                    }
                    catch (InvalidOperationException ex)
                    {
                        clinic.Logger.LogWarning(ex.Message);
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "4":
                    Patient[] patients =
                        clinic.WaitingRoom.ToArray();

                    if (patients.Length == 0)
                    {
                        Console.WriteLine("Черга порожня.");
                    }
                    else
                    {
                        for (int i = 0; i < patients.Length; i++)
                        {
                            Console.WriteLine(
                                (i + 1) +
                                ". " +
                                patients[i].FullName);
                        }
                    }
                    break;

                case "0":
                    return;
            }
        }
    }

    static void TreatmentPlansMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("----- Плани лікування -----");
            Console.WriteLine("1. Показати всі плани");
            Console.WriteLine("2. Додати план лікування");
            Console.WriteLine("3. Плани пацієнта");
            Console.WriteLine("4. Активувати план");
            Console.WriteLine("5. Завершити план");
            Console.WriteLine("6. Скасувати план");
            Console.WriteLine("7. Інформація про тип TreatmentPlan");
            Console.WriteLine("0. Назад");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    {
                        TreatmentPlan[] plans = clinic.TreatmentPlans.GetAll();

                        if (plans.Length == 0)
                        {
                            Console.WriteLine("Планів немає.");
                        }
                        else
                        {
                            for (int i = 0; i < plans.Length; i++)
                            {
                                Console.WriteLine(
                                    $"ID: {plans[i].Id}, " +
                                    $"PatientId: {plans[i].PatientId}, " +
                                    $"Diagnosis: {plans[i].Diagnosis}, " +
                                    $"DurationDays: {plans[i].DurationDays}, " +
                                    $"Status: {plans[i].Status}");
                            }
                        }

                        break;
                    }

                case "2":
                    {
                        TreatmentPlan plan =
                            FormBuilder.Build<TreatmentPlan>();

                        clinic.TreatmentPlans.Add(plan);

                        break;
                    }

                case "3":
                    {
                        Console.Write("ID пацієнта: ");

                        if (!int.TryParse(Console.ReadLine(), out int patientId))
                        {
                            Console.WriteLine("Некоректний ID.");
                            break;
                        }

                        TreatmentPlan[] plans =
                            clinic.TreatmentPlans.GetByPatient(patientId);

                        if (plans.Length == 0)
                        {
                            Console.WriteLine("Планів не знайдено.");
                        }
                        else
                        {
                            for (int i = 0; i < plans.Length; i++)
                            {
                                Console.WriteLine(
                                    $"ID: {plans[i].Id}, " +
                                    $"Diagnosis: {plans[i].Diagnosis}, " +
                                    $"DurationDays: {plans[i].DurationDays}, " +
                                    $"Status: {plans[i].Status}");
                            }
                        }

                        break;
                    }

                case "4":
                    {
                        Console.Write("ID плану: ");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Некоректний ID.");
                            break;
                        }

                        TreatmentPlan? plan =
                            clinic.TreatmentPlans.GetById(id);

                        if (plan == null)
                        {
                            Console.WriteLine("План не знайдено.");
                        }
                        else if (!plan.Activate())
                        {
                            Console.WriteLine("Неможливо активувати план.");
                        }
                        else
                        {
                            Console.WriteLine("План активовано.");
                            clinic.Logger.LogInfo("Активовано план лікування #" + plan.Id);
                        }

                        break;
                    }

                case "5":
                    {
                        Console.Write("ID плану: ");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Некоректний ID.");
                            break;
                        }

                        TreatmentPlan? plan =
                            clinic.TreatmentPlans.GetById(id);
                        if (plan == null)
                        {
                            Console.WriteLine("План не знайдено.");
                        }
                        else if (!clinic.TreatmentPlans.Complete(id))
                        {
                            Console.WriteLine("Неможливо завершити план.");
                        }
                        else
                        {
                            Console.WriteLine("План завершено.");
                        }

                        break;
                    }

                case "6":
                    {
                        Console.Write("ID плану: ");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Некоректний ID.");
                            break;
                        }

                        TreatmentPlan? plan =
                            clinic.TreatmentPlans.GetById(id);

                        if (plan == null)
                        {
                            Console.WriteLine("План не знайдено.");
                        }
                        else if (!plan.Cancel())
                        {
                            Console.WriteLine("Неможливо скасувати план.");
                        }
                        else
                        {
                            Console.WriteLine("План скасовано.");
                            clinic.Logger.LogInfo("Скасовано план лікування #" + plan.Id);
                        }

                        break;
                    }

                case "7":
                    {
                        ModelValidator.PrintInfo(
                            typeof(TreatmentPlan));

                        break;
                    }

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    static void FilesMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Файли ===");
            Console.WriteLine("1. Останні рядки лога");
            Console.WriteLine("2. Очистити лог");
            Console.WriteLine("3. Експортувати всі звіти");
            Console.WriteLine("4. Імпорт пацієнтів з CSV");
            Console.WriteLine("0. Назад");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Скільки рядків показати: ");

                    if (!int.TryParse(Console.ReadLine(), out int n))
                    {
                        clinic.Logger.LogWarning(
                            "Некоректне число рядків для перегляду логу");

                        Console.WriteLine("Некоректне число.");
                        break;
                    }

                    string[] lines = clinic.Logger.GetLastLines(n);

                    if (lines.Length == 0)
                    {
                        Console.WriteLine("Лог порожній.");
                    }
                    else
                    {
                        for (int i = 0; i < lines.Length; i++)
                        {
                            Console.WriteLine(lines[i]);
                        }
                    }

                    break;

                case "2":
                    clinic.Logger.Clear();
                    Console.WriteLine("Лог очищено.");
                    break;

                case "3":

                    string[] files =
                        clinic.Exporter.ExportAll();

                    Console.WriteLine(
                        "Створені файли:");

                    for (int i = 0; i < files.Length; i++)
                    {
                        Console.WriteLine(files[i]);
                    }

                    break;

                case "4":

                    Console.Write("Шлях до CSV файлу: ");
                    string? filePath =
                        Console.ReadLine();

                    CsvImporter importer =
                        new CsvImporter();

                    ImportResult result =
                        importer.ImportPatients(
                            clinic,
                            filePath ?? "");

                    result.Print();

                    break;

                case "0":
                    return;
            }
        }
    }

    static void ReportsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("----- Звіти -----");
            Console.WriteLine("1. Спеціальності");
            Console.WriteLine("2. Найзавантаженіший лікар");
            Console.WriteLine("3. Пацієнти з кількома візитами");
            Console.WriteLine("4. Топ-3 лікарів за виручкою");
            Console.WriteLine("5. Чи є термінові записи");
            Console.WriteLine("6. Активні спеціальності");
            Console.WriteLine("7. Виручка по місяцях");
            Console.WriteLine("0. Назад");

            Console.Write("\nОберіть: ");
            string choice = Console.ReadLine();

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    {
                        foreach (var item in clinic.Reports.GetSpecialityStats())
                        {
                            Console.WriteLine(item);
                        }
                        break;
                    }

                case "2":
                    {
                        string? doctor =
                            clinic.Reports.FindBusiestDoctorName();

                        Console.WriteLine(
                            doctor ?? "Немає лікарів");

                        break;
                    }

                case "3":
                    {
                        Console.Write("Мінімальна кількість візитів: ");
                        int n;
                        
                        while (!int.TryParse(Console.ReadLine(), out n) || n < 0)

                        {
                            Console.Write("Некоректне число. Спробуйте ще раз: ");
                        }
                        
                        foreach (var patient in

                        clinic.Reports.GetPatientsWithMultipleVisits(n))

                        {
                            Console.WriteLine(patient);
                        }
                        break;
                        }

                case "4":
                    {
                        int i = 1;

                        foreach (var doctor in
                            clinic.Reports.GetTopEarners(3))
                        {
                            Console.WriteLine(
                                $"{i}. {doctor.FullName} – {doctor.TotalRevenue:F2} грн");

                            i++;
                        }

                        break;
                    }

                case "5":
                    {
                        bool hasUrgent =
                            clinic.Reports
                                .HasAnyUrgentAppointments();

                        Console.WriteLine(
                            hasUrgent ? "Так" : "Ні");

                        break;
                    }

                case "6":
                    {
                        foreach (var speciality in
                            clinic.Reports
                                .GetActiveSpecialities())
                        {
                            Console.WriteLine(speciality);
                        }

                        break;
                    }

                case "7":
                    {
                        foreach (var item in
                            clinic.Reports
                                .GetMonthlyRevenue())
                        {
                            Console.WriteLine(
                                $"{item.Year}/{item.Month.ToString("D2")} - {item.Total:F2} грн");
                        }

                        break;
                    }

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }

            Console.WriteLine(
                "\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }
    }

    static void FunctionalMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("----- Фільтри -----");
            Console.WriteLine("1. Неоплачені прийоми");
            Console.WriteLine("2. Майбутні прийоми дорожчі за N грн");
            Console.WriteLine("3. Повнолітні пацієнти");
            Console.WriteLine("4. Лікарі з хоча б одним записом");
            Console.WriteLine("5. Термінові і майбутні");
            Console.WriteLine("6. Термінові або прострочені");
            Console.WriteLine("7. Дві дії над кожним записом");
            Console.WriteLine("8. Повний пайплайн");
            Console.WriteLine("0. Назад");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    {
                        var unpaid =
                            clinic.Appointments
                                .GetAll()
                                .Unpaid()
                                .ToArray();

                        foreach (var a in unpaid)
                        {
                            Console.WriteLine(a);
                        }

                        Console.WriteLine(
                            "Сума: " +
                            unpaid.TotalCost().ToString("F2"));

                        break;
                    }

                case "2":
                    {
                        Console.Write("Поріг, грн: ");

                        if (!decimal.TryParse(
                            Console.ReadLine(),
                            out decimal limit))
                        {
                            break;
                        }

                        var result =
                            clinic.Appointments
                                .GetAll()
                                .Upcoming()
                                .CostAbove(limit);

                        foreach (var a in result)
                        {
                            Console.WriteLine(a);
                        }

                        break;
                    }

                case "3":
                    {
                        var adults =
                            clinic.Patients
                                .GetAll()
                                .Adults();

                        foreach (var patient in adults)
                        {
                            Console.WriteLine(patient);
                        }

                        break;
                    }

                case "4":
                    {
                        var doctors =
                            clinic.Doctors
                                .GetAll()
                                .WithAppointments(
                                    clinic.Appointments.GetAll());

                        foreach (var doctor in doctors)
                        {
                            Console.WriteLine(doctor);
                        }

                        break;
                    }

                case "5":
                    {
                        AppointmentFilter filter =
                            new AppointmentFilter();

                        var result =
                            filter
                            .Add(a => a is UrgentAppointment)
                            .And(a => a.IsUpcoming)
                            .Apply(clinic.Appointments.GetAll());

                        foreach (var a in result)
                        {
                            Console.WriteLine(a);
                        }

                        break;
                    }

                case "6":
                    {
                        AppointmentFilter filter =
                            new AppointmentFilter();

                        var result =
                            filter
                            .Add(a => a is UrgentAppointment)
                            .Or(a => a.ScheduledAt < DateTime.Now)
                            .Apply(clinic.Appointments.GetAll());

                        foreach (var a in result)
                        {
                            Console.WriteLine(a);
                        }

                        break;
                    }

                case "7":
                    {
                        AppointmentProcessor processor =
                            new AppointmentProcessor();
                        processor.Combine(
                        a => Console.WriteLine(a),
                        a => clinic.Logger.LogInfo(
                            "Оброблено запис #" + a.Id));

                        processor.Execute(
                            clinic.Appointments.GetAll());

                        break;
                    }

                case "8":
                    {
                        clinic.Pipeline.Reset();

                        int count =
                            clinic.Pipeline
                            .Filter(a => !a.IsCancelled)
                            .Then(a => Console.WriteLine(a))
                            .Execute(
                                clinic.Appointments.GetAll());

                        Console.WriteLine(
                            "Оброблено: " +
                            count +
                            " записів.");

                        break;
                    }

                case "0":
                    return;
            }
        }
    }

    static void ShowPatientSummary(Clinic clinic)
    {
        Console.Write("ID пацієнта: ");
        if (!int.TryParse(Console.ReadLine(), out int patientId)) return;
        clinic.MedicalRecords.DisplayPatientSummary(patientId);
    }

    static void ShowPatientRecords(Clinic clinic)
    {
        Console.Write("ID пацієнта: ");
        if (!int.TryParse(Console.ReadLine(), out int patientId)) return;
        MedicalRecord[] records = clinic.MedicalRecords.GetByPatient(patientId);
        clinic.MedicalRecords.DisplayList(records);
    }

    static void ShowDoctorRecords(Clinic clinic)
    {
        Console.Write("ID лікаря: ");
        if (!int.TryParse(Console.ReadLine(), out int doctorId)) return;
        MedicalRecord[] records = clinic.MedicalRecords.GetByDoctor(doctorId);
        clinic.MedicalRecords.DisplayList(records);
    }

    static void AddDiagnosisStub(Clinic clinic)
    {
        try
        {
            clinic.MedicalRecords.Add(new Diagnosis(1, 1, DateTime.Now, "M54", "Біль у спині", false));
            Console.WriteLine("Тестовий діагноз успішно додано!");
            clinic.Logger.LogInfo("Додано діагноз");
        }
        catch (Exception ex)
        {
            clinic.Logger.LogWarning(ex.Message);
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }

    static void AddLabResultStub(Clinic clinic)
    {
        try
        {
            clinic.MedicalRecords.Add(new LabResult(1, 1, DateTime.Now, "Загальний аналіз крові", 5.0, "одиниць", "4-9", true));
            Console.WriteLine("Тестовий аналіз успішно додано!");
            clinic.Logger.LogInfo("Додано результат аналізу");
        }
        catch (Exception ex)
        {
            clinic.Logger.LogWarning(ex.Message);
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }

    static void AddPrescriptionStub(Clinic clinic)
    {
        try
        {
            clinic.MedicalRecords.Add(new Prescription(1, 1, DateTime.Now, "Ібупрофен", "400мг", 3, "Приймати за потреби"));
            Console.WriteLine("Тестовий рецепт успішно додано!");
            clinic.Logger.LogInfo("Додано рецепт");
        }
        catch (Exception ex)
        {
            clinic.Logger.LogWarning(ex.Message);
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }

    static void PatientsMenu(Clinic clinic)
    {
        Console.WriteLine(
            "Пацієнтів у системі: " +
            clinic.Patients.Count);
    }

    static List<DoctorStats> CollectDoctorStats(Clinic clinic)
    {
        List<DoctorStats> result = new List<DoctorStats>();

        foreach (DoctorStats item in clinic.Analytics.ComputeDoctorStats())
        {
            result.Add(item);
        }

        return result;
    }

    static List<PatientStats> CollectPatientStats(Clinic clinic)
    {
        List<PatientStats> result = new List<PatientStats>();

        foreach (PatientStats item in clinic.Analytics.ComputePatientStats())
        {
            result.Add(item);
        }

        return result;
    }

    static void AnalyticsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("---- Аналітика ----");
            Console.WriteLine("1. Лікарі за навантаженням");
            Console.WriteLine("2. Лікарі за виручкою");
            Console.WriteLine("3. Лікарі за іменем");
            Console.WriteLine("4. Пацієнти за кількістю візитів");
            Console.WriteLine("5. Пацієнти за витратами");
            Console.WriteLine("0. Назад");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    {
                        List<DoctorStats> stats =
                            CollectDoctorStats(clinic);

                        stats.Sort();

                        foreach (DoctorStats item in stats)
                        {
                            Console.WriteLine(item);
                        }

                        break;
                    }

                case "2":
                    {
                        List<DoctorStats> stats =
                            CollectDoctorStats(clinic);

                        stats.Sort(new DoctorStatsByRevenue());

                        foreach (DoctorStats item in stats)
                        {
                            Console.WriteLine(item);
                        }

                        break;
                    }

                case "3":
                    {
                        List<DoctorStats> stats =
                            CollectDoctorStats(clinic);

                        stats.Sort(new DoctorStatsByName());

                        foreach (DoctorStats item in stats)
                        {
                            Console.WriteLine(item);
                        }

                        break;
                    }

                case "4":
                    {
                        List<PatientStats> stats =
                            CollectPatientStats(clinic);

                        stats.Sort();

                        foreach (PatientStats item in stats)
                        {
                            Console.WriteLine(item);
                        }

                        break;
                    }

                case "5":
                    {
                        List<PatientStats> stats =
                            CollectPatientStats(clinic);

                        stats.Sort(new PatientStatsBySpent());

                        foreach (PatientStats item in stats)
                        {
                            Console.WriteLine(item);
                        }

                        break;
                    }

                case "0":
                    return;
            }
        }
    }
}
