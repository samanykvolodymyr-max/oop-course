using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ClinicApp;
using ClinicApp.Comparators;
using ClinicApp.Enums;
using ClinicApp.Events;
using ClinicApp.Extensions;
using ClinicApp.Interfaces;
using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

Clinic clinic = new Clinic("Медична Клініка");
clinic.Appointments.AppointmentBooked += OnAppointmentBookedConsole;

clinic.Patients.Add(new Patient("Дмитро", "Коваленко", new DateTime(1995, 8, 24), BloodType.ABPositive, "0631112233"));
clinic.Patients.Add(new Patient("Анна", "Шевченко", new DateTime(2015, 1, 5), BloodType.ANegative, "0974445566"));
clinic.Patients.Add(new Patient("Сергій", "Григоренко"));
clinic.Patients.Add(new Patient());
clinic.Patients.Add(new Patient("Вікторія", "Ткачук", new DateTime(1980, 12, 10), BloodType.OPositive, "0502223344"));

Doctor d1 = new Doctor("Василь", "Мельник", Speciality.Orthopedics, "DOC-777", "0509998877", new WorkSchedule(10, 19));
d1.Schedule = new WorkSchedule(8, 16);
Doctor d2 = new Doctor("Ірина", "Лисенко", Speciality.Dermatology) { Schedule = new WorkSchedule(8, 14) };
Doctor d3 = new Doctor();
Doctor d4 = new Doctor("Олексій", "Бойко", Speciality.Surgery, "DOC-101", "0670001122", new WorkSchedule(9, 18));

clinic.Doctors.Add(d1);
clinic.Doctors.Add(d2);
clinic.Doctors.Add(d3);
clinic.Doctors.Add(d4);

clinic.Appointments.Book(1, 1, DateTime.Now.AddDays(1).AddHours(2));
clinic.Appointments.BookUrgent(2, 2, DateTime.Now.AddDays(1).AddHours(3), "біль у грудях");
clinic.Appointments.BookSpecialist(3, 4, DateTime.Now.AddDays(1).AddHours(4), "кардіологія", 60);

clinic.MedicalRecords.Add(new Diagnosis(1, 1, DateTime.Today.AddDays(-30), "I10", "Гіпертонічна хвороба", isChronic: true));
clinic.MedicalRecords.Add(new Diagnosis(1, 2, DateTime.Today.AddDays(-5), "J06.9", "Гострий ринофарингіт", isChronic: false));
clinic.MedicalRecords.Add(new LabResult(1, 1, DateTime.Today.AddDays(-10), "Гемоглобін", 145, "г/л", "120–160", isNormal: true));
clinic.MedicalRecords.Add(new LabResult(1, 2, DateTime.Today.AddDays(-2), "Холестерин", 6.2, "ммоль/л", "< 5.2", isNormal: false));
clinic.MedicalRecords.Add(new Prescription(1, 1, DateTime.Today.AddDays(-5), "Лізиноприл", "10 мг", 30, "1 раз на добу вранці"));

clinic.MedicalRecords.Add(new Prescription(2, 2, DateTime.Today.AddDays(-40), "Амоксицилін", "500 мг", 10, "3 рази на добу"));
clinic.MedicalRecords.Add(new Diagnosis(2, 3, DateTime.Today.AddDays(-15), "L30.9", "Дерматит неуточнений"));
clinic.MedicalRecords.Add(new LabResult(3, 4, DateTime.Today.AddDays(-1), "Глюкоза", 4.8, "ммоль/л", "3.3–5.5", isNormal: true));

Console.WriteLine("\n== new vs override ==");
UrgentAppointment urgentObj = new UrgentAppointment(1, 1, DateTime.Now.AddHours(2), "тест");
Appointment appRef = urgentObj;
UrgentAppointment urgentRef = urgentObj;

Console.WriteLine($"Через Appointment:       {appRef.GetDescription()} | пріоритет {appRef.GetPriority()}");
Console.WriteLine($"Через UrgentAppointment: {urgentRef.GetDescription()} | пріоритет {urgentRef.GetPriority()}");

if (clinic.Session.Exists())
{
    Console.Write("\nЗнайдено збережену сесію. Завантажити? (y/n): ");
    string answer = Console.ReadLine() ?? "";
    if (answer.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
    {
        int loaded = clinic.Session.Load(clinic);
        Console.WriteLine($"Завантажено {loaded} пацієнтів.");
        clinic.Logger.LogInfo($"Завантажено сесію: {loaded} пацієнтів");
    }
}

while (true)
{
    Console.WriteLine("\n╔══════════════════════════════════════════════╗");
    Console.WriteLine("║           МЕДИЧНА КЛІНІКА                    ║");
    Console.WriteLine("╠══════════════════════════════════════════════╣");
    Console.WriteLine("║  1.  Пацієнти        — реєстрація, пошук     ║");
    Console.WriteLine("║  2.  Лікарі          — персонал, розклад     ║");
    Console.WriteLine("║  3.  Записи          — прийоми, скасування   ║");
    Console.WriteLine("║  4.  Медична картка  — діагнози, рецепти     ║");
    Console.WriteLine("║  5.  Рахунки         — оплата, борги         ║");
    Console.WriteLine("║  6.  Черга           — очікування, прийом    ║");
    Console.WriteLine("║  7.  Звіт            — загальна статистика   ║");
    Console.WriteLine("║  8.  Аналітика       — рейтинги, виручка     ║");
    Console.WriteLine("║  9.  Плани лікування — рефлексія, атрибути   ║");
    Console.WriteLine("║  10. Файли           — лог, звіти, імпорт    ║");
    Console.WriteLine("║  11. Звіти           — LINQ-аналітика        ║");
    Console.WriteLine("║  12. Фільтри         — Func, Action, Pipeline║");
    Console.WriteLine("║  0.  Вийти                                   ║");
    Console.WriteLine("╚══════════════════════════════════════════════╝");
    Console.Write("Оберіть розділ: ");

    string choice = Console.ReadLine()!;
    if (choice == "1") PatientMenu(clinic);
    else if (choice == "2") DoctorMenu(clinic);
    else if (choice == "3") AppointmentMenu(clinic);
    else if (choice == "4") MedicalRecordMenu(clinic);
    else if (choice == "5") BillingMenu(clinic);
    else if (choice == "6") WaitingRoomMenu(clinic);
    else if (choice == "7") clinic.GenerateReport();
    else if (choice == "8") AnalyticsMenu(clinic);
    else if (choice == "9") TreatmentPlansMenu(clinic);
    else if (choice == "10") FilesMenu(clinic);
    else if (choice == "11") ReportsMenu(clinic);
    else if (choice == "12") FunctionalMenu(clinic);
    else if (choice == "0")
    {
        clinic.Tracker.PrintSummary();
        clinic.Tracker.SaveSummary();

        Console.Write("Зберегти сесію? (y/n): ");
        string saveAnswer = Console.ReadLine() ?? "";
        if (saveAnswer.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            clinic.Session.Save(clinic);
            Console.WriteLine("Сесію збережено.");
            clinic.Logger.LogInfo("Сесію збережено");
        }
        break;
    }
}

void PatientMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n--- ПАЦІЄНТИ ---");
        Console.WriteLine("1. Показати всіх");
        Console.WriteLine("2. Додати пацієнта");
        Console.WriteLine("3. Знайти за ім'ям");
        Console.WriteLine("4. Видалити");
        Console.WriteLine("5. Статистика");
        Console.WriteLine("0. Назад");
        Console.Write("Опція: ");

        string choice = Console.ReadLine()!;
        if (choice == "1") c.Patients.DisplayAll();
        else if (choice == "2")
        {
            try
            {
                Console.Write("Ім'я: ");
                string fName = Console.ReadLine()!;
                Console.Write("Прізвище: ");
                string lName = Console.ReadLine()!;
                Patient patient = new Patient(fName, lName);
                c.Patients.Add(patient);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "3")
        {
            Console.Write("Введіть частину імені: ");
            string search = Console.ReadLine()!;
            Patient[] found = c.Patients.FindByName(search);
            for (int i = 0; i < found.Length; i++) Console.WriteLine(found[i].ToString());
        }
        else if (choice == "4")
        {
            Console.Write("ID для видалення: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                Console.WriteLine(c.Patients.Remove(id) ? "Видалено." : "Не знайдено.");
            }
        }
        else if (choice == "5") c.Patients.DisplayStats();
        else if (choice == "0") break;
    }
}

void DoctorMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n--- ЛІКАРІ ---");
        Console.WriteLine("1. Показати всіх");
        Console.WriteLine("2. Додати лікаря");
        Console.WriteLine("3. Знайти за спеціальністю");
        Console.WriteLine("4. Видалити");
        Console.WriteLine("5. Вільні години лікаря");
        Console.WriteLine("0. Назад");
        Console.Write("Опція: ");

        string choice = Console.ReadLine()!;
        if (choice == "1") c.Doctors.DisplayAll();
        else if (choice == "2")
        {
            try
            {
                Console.Write("Ім'я: ");
                string fName = Console.ReadLine()!;
                Console.Write("Прізвище: ");
                string lName = Console.ReadLine()!;
                Console.Write("Початок роботи (година 0-23): ");
                int start = int.Parse(Console.ReadLine()!);
                Console.Write("Кінець роботи (година 1-24): ");
                int end = int.Parse(Console.ReadLine()!);

                WorkSchedule schedule = new WorkSchedule(start, end);
                Doctor doctor = new Doctor(fName, lName, Speciality.General, "DOC-000", "0000000000", schedule);
                c.Doctors.Add(doctor);
                c.Logger.LogInfo($"Додано лікаря #{doctor.Id}: {doctor.FullName}");
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "3")
        {
            Console.Write("Спеціальність: ");
            string search = Console.ReadLine()!;
            Doctor[] found = c.Doctors.FindBySpeciality(search);
            for (int i = 0; i < found.Length; i++) Console.WriteLine(found[i].ToString());
        }
        else if (choice == "4")
        {
            Console.Write("ID для видалення: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                Console.WriteLine(c.Doctors.Remove(id) ? "Видалено." : "Не знайдено.");
            }
        }
        else if (choice == "5")
        {
            Console.Write("ID лікаря: ");
            if (!int.TryParse(Console.ReadLine()!, out int dId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Doctor? doc = c.Doctors.FindById(dId);
            if (doc == null)
            {
                Console.WriteLine("Лікаря не знайдено");
                continue;
            }

            Console.Write("Дата (dd.MM.yyyy): ");
            if (!DateTime.TryParseExact(Console.ReadLine()!, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Помилка: Введено некоректну дату.");
                c.Logger.LogWarning("Помилка введення: Введено некоректну дату.");
                continue;
            }

            Console.Write("Скільки слотів: ");
            if (!int.TryParse(Console.ReadLine()!, out int slotCount))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            try
            {
                ISchedulable schedulable = doc;
                DateTime[] slots = schedulable.GetAvailableSlots(date, slotCount);
                for (int i = 0; i < slots.Length; i++)
                {
                    Console.WriteLine(slots[i].ToString("HH:mm"));
                }
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "0") break;
    }
}

void AppointmentMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n--- ЗАПИСИ ---");
        Console.WriteLine("1. Усі майбутні записи");
        Console.WriteLine("2. Забронювати прийом");
        Console.WriteLine("3. Скасувати запис");
        Console.WriteLine("4. Завершити прийом");
        Console.WriteLine("8. Скасувати всі записи пацієнта");
        Console.WriteLine("9. За типом прийому");
        Console.WriteLine("0. Назад");
        Console.Write("Опція: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            c.Appointments.DisplayList(c.Appointments.GetUpcoming());
        }
        else if (choice == "2")
        {
            try
            {
                Console.WriteLine("\n--- Список пацієнтів ---");
                c.Patients.DisplayAll();
                Console.WriteLine("--- Список лікарів ---");
                c.Doctors.DisplayAll();

                Console.Write("Введіть ID пацієнта: ");
                int pId = int.Parse(Console.ReadLine()!);
                Console.Write("Введіть ID лікаря: ");
                int dId = int.Parse(Console.ReadLine()!);

                c.Appointments.Book(pId, dId, DateTime.Now.AddDays(1));
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "3")
        {
            Console.Write("ID запису для скасування: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                Console.Write("Причина: ");
                string reason = Console.ReadLine()!;
                c.Appointments.Cancel(id, reason);
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "4")
        {
            Console.Write("ID запису для завершення: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                c.Appointments.Complete(id);
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "8")
        {
            Console.Write("ID пацієнта: ");
            if (!int.TryParse(Console.ReadLine()!, out int pId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Console.Write("Причина (Enter — без причини): ");
            string reason = Console.ReadLine()!;

            int cancelledCount = c.Appointments.CancelAllByPatient(pId, reason);
            Console.WriteLine($"Скасовано записів: {cancelledCount}");
        }
        else if (choice == "9")
        {
            Console.WriteLine("1 — термінові, 2 — консультації, 3 — звичайні");
            Console.Write("Оберіть: ");
            string typeChoice = Console.ReadLine()!;
            if (typeChoice == "1")
            {
                c.Appointments.DisplayList(c.Appointments.GetUrgent());
            }
            else if (typeChoice == "2")
            {
                c.Appointments.DisplayList(c.Appointments.GetSpecialist());
            }
            else if (typeChoice == "3")
            {
                c.Appointments.DisplayList(c.Appointments.GetRegular());
            }
        }
        else if (choice == "0") break;
    }
}

void MedicalRecordMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n── МЕДИЧНА КАРТКА ────────────");
        Console.WriteLine("1 — Картка пацієнта");
        Console.WriteLine("2 — Усі записи пацієнта");
        Console.WriteLine("3 — Додати діагноз");
        Console.WriteLine("4 — Додати аналіз");
        Console.WriteLine("5 — Додати рецепт");
        Console.WriteLine("6 — Записи лікаря");
        Console.WriteLine("0 — Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            Console.Write("ID пацієнта: ");
            if (int.TryParse(Console.ReadLine()!, out int pId))
            {
                c.MedicalRecords.DisplayPatientSummary(pId);
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "2")
        {
            Console.Write("ID пацієнта: ");
            if (int.TryParse(Console.ReadLine()!, out int pId))
            {
                MedicalRecord[] records = c.MedicalRecords.GetByPatient(pId);
                for (int i = 0; i < records.Length; i++)
                {
                    Console.WriteLine($"{records[i].GetRecordType()}: {records[i].GetSummary()}");
                }
                if (records.Length == 0)
                {
                    Console.WriteLine("Записи не знайдено.");
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "3")
        {
            Console.WriteLine("\n--- Список пацієнтів ---");
            c.Patients.DisplayAll();
            Console.WriteLine("--- Список лікарів ---");
            c.Doctors.DisplayAll();

            Console.Write("ID пацієнта: ");
            if (!int.TryParse(Console.ReadLine()!, out int pId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Console.Write("ID лікаря: ");
            if (!int.TryParse(Console.ReadLine()!, out int dId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            if (c.Patients.FindById(pId) == null || c.Doctors.FindById(dId) == null)
            {
                Console.WriteLine("Пацієнта або лікаря з таким ID не знайдено.");
                continue;
            }

            Console.Write("Код діагнозу (напр. J06.9): ");
            string code = Console.ReadLine()!;
            Console.Write("Опис: ");
            string desc = Console.ReadLine()!;
            Console.Write("Хронічне? (1=так, 0=ні): ");
            string chronicStr = Console.ReadLine()!;
            bool isChronic = chronicStr == "1";

            try
            {
                c.MedicalRecords.Add(new Diagnosis(pId, dId, DateTime.Today, code, desc, isChronic));
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "4")
        {
            Console.WriteLine("\n--- Список пацієнтів ---");
            c.Patients.DisplayAll();
            Console.WriteLine("--- Список лікарів ---");
            c.Doctors.DisplayAll();

            Console.Write("ID пацієнта: ");
            if (!int.TryParse(Console.ReadLine()!, out int pId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Console.Write("ID лікаря: ");
            if (!int.TryParse(Console.ReadLine()!, out int dId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            if (c.Patients.FindById(pId) == null || c.Doctors.FindById(dId) == null)
            {
                Console.WriteLine("Пацієнта або лікаря з таким ID не знайдено.");
                continue;
            }

            Console.Write("Назва аналізу: ");
            string testName = Console.ReadLine()!;
            Console.Write("Значення (число): ");
            if (!double.TryParse(Console.ReadLine()!, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Console.Write("Одиниці виміру: ");
            string unit = Console.ReadLine()!;
            Console.Write("Норма (напр. 4.0–9.0): ");
            string range = Console.ReadLine()!;
            Console.Write("В нормі? (1=так, 0=ні): ");
            string normStr = Console.ReadLine()!;
            bool isNormal = normStr == "1";

            try
            {
                c.MedicalRecords.Add(new LabResult(pId, dId, DateTime.Today, testName, val, unit, range, isNormal));
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "5")
        {
            Console.WriteLine("\n--- Список пацієнтів ---");
            c.Patients.DisplayAll();
            Console.WriteLine("--- Список лікарів ---");
            c.Doctors.DisplayAll();

            Console.Write("ID пацієнта: ");
            if (!int.TryParse(Console.ReadLine()!, out int pId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Console.Write("ID лікаря: ");
            if (!int.TryParse(Console.ReadLine()!, out int dId))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            if (c.Patients.FindById(pId) == null || c.Doctors.FindById(dId) == null)
            {
                Console.WriteLine("Пацієнта або лікаря з таким ID не знайдено.");
                continue;
            }

            Console.Write("Препарат: ");
            string med = Console.ReadLine()!;
            Console.Write("Дозування (10 мг): ");
            string dosage = Console.ReadLine()!;
            Console.Write("Кількість днів: ");
            if (!int.TryParse(Console.ReadLine()!, out int days))
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
                continue;
            }

            Console.Write("Інструкція (Enter — пропустити): ");
            string instr = Console.ReadLine()!;

            try
            {
                c.MedicalRecords.Add(new Prescription(pId, dId, DateTime.Today, med, dosage, days, instr));
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "6")
        {
            Console.Write("ID лікаря: ");
            if (int.TryParse(Console.ReadLine()!, out int dId))
            {
                MedicalRecord[] records = c.MedicalRecords.GetByDoctor(dId);
                c.MedicalRecords.DisplayList(records);
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "0") break;
    }
}

void BillingMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n── Рахунки ───────────────────");
        Console.WriteLine("1. Борги пацієнта");
        Console.WriteLine("2. Всі неоплачені записи");
        Console.WriteLine("3. Оплатити запис");
        Console.WriteLine("4. Загальний борг клініки");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            Console.Write("ID пацієнта: ");
            if (int.TryParse(Console.ReadLine()!, out int pId))
            {
                IPayable[] unpaid = c.Billing.GetUnpaidByPatient(pId);
                if (unpaid.Length > 0)
                {
                    Console.WriteLine($"Неоплачені записи пацієнта #{pId}:");
                }
                c.Billing.DisplayUnpaid(unpaid);
                Console.WriteLine($"Борг: {c.Billing.GetPatientDebt(pId):F2} грн");
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "2")
        {
            IPayable[] unpaid = c.Billing.GetAllUnpaid();
            c.Billing.DisplayUnpaid(unpaid);
        }
        else if (choice == "3")
        {
            Console.Write("ID запису для оплати: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                if (c.Billing.PayAppointment(id))
                {
                    Console.WriteLine($"Запис [{id}] оплачено.");
                }
                else
                {
                    Console.WriteLine("Не вдалося оплатити: запис не знайдено, вже оплачено або скасовано.");
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "4")
        {
            Console.WriteLine($"Загальний борг по клініці: {c.Billing.GetTotalDebt():F2} грн");
        }
        else if (choice == "0") break;
    }
}

void WaitingRoomMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n── Черга ───────────────────────");
        Console.WriteLine("1. Додати пацієнта до черги");
        Console.WriteLine("2. Прийняти першого");
        Console.WriteLine("3. Хто перший?");
        Console.WriteLine("4. Переглянути всю чергу");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            Console.Write("ID пацієнта: ");
            if (int.TryParse(Console.ReadLine()!, out int pId))
            {
                Patient? p = c.Patients.FindById(pId);
                if (p != null)
                {
                    c.WaitingRoom.Enqueue(p);
                    Console.WriteLine($"Пацієнта {p.FullName} додано до черги.");
                }
                else
                {
                    Console.WriteLine("Пацієнта не знайдено.");
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "2")
        {
            try
            {
                Patient first = c.WaitingRoom.Dequeue();
                Console.WriteLine($"Прийнято: {first.FullName}. У черзі лишилось: {c.WaitingRoom.Count}");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "3")
        {
            try
            {
                Patient first = c.WaitingRoom.Peek();
                Console.WriteLine($"Перший у черзі: {first.FullName}");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"Помилка: {e.Message}");
                c.Logger.LogWarning($"Помилка введення: {e.Message}");
            }
        }
        else if (choice == "4")
        {
            Patient[] queueArray = c.WaitingRoom.ToArray();
            if (queueArray.Length == 0)
            {
                Console.WriteLine("Черга порожня.");
            }
            else
            {
                Console.WriteLine("=== Поточна черга ===");
                for (int i = 0; i < queueArray.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {queueArray[i].FullName} (ID: {queueArray[i].Id})");
                }
            }
        }
        else if (choice == "0") break;
    }
}

List<DoctorStats> CollectDoctorStats(Clinic clinic)
{
    List<DoctorStats> list = new List<DoctorStats>();
    foreach (DoctorStats stats in clinic.Analytics.ComputeDoctorStats())
    {
        list.Add(stats);
    }
    return list;
}

List<PatientStats> CollectPatientStats(Clinic clinic)
{
    List<PatientStats> list = new List<PatientStats>();
    foreach (PatientStats stats in clinic.Analytics.ComputePatientStats())
    {
        list.Add(stats);
    }
    return list;
}

void AnalyticsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n── Аналітика ───────────────────");
        Console.WriteLine("1. Лікарі за навантаженням");
        Console.WriteLine("2. Лікарі за виручкою");
        Console.WriteLine("3. Лікарі за іменем");
        Console.WriteLine("4. Пацієнти за кількістю візитів");
        Console.WriteLine("5. Пацієнти за витратами");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            List<DoctorStats> stats = CollectDoctorStats(clinic);
            stats.Sort();
            for (int i = 0; i < stats.Count; i++) Console.WriteLine(stats[i]);
        }
        else if (choice == "2")
        {
            List<DoctorStats> stats = CollectDoctorStats(clinic);
            stats.Sort(new DoctorStatsByRevenue());
            for (int i = 0; i < stats.Count; i++) Console.WriteLine(stats[i]);
        }
        else if (choice == "3")
        {
            List<DoctorStats> stats = CollectDoctorStats(clinic);
            stats.Sort(new DoctorStatsByName());
            for (int i = 0; i < stats.Count; i++) Console.WriteLine(stats[i]);
        }
        else if (choice == "4")
        {
            List<PatientStats> stats = CollectPatientStats(clinic);
            stats.Sort();
            for (int i = 0; i < stats.Count; i++) Console.WriteLine(stats[i]);
        }
        else if (choice == "5")
        {
            List<PatientStats> stats = CollectPatientStats(clinic);
            stats.Sort(new PatientStatsBySpent());
            for (int i = 0; i < stats.Count; i++) Console.WriteLine(stats[i]);
        }
        else if (choice == "0") break;
    }
}

void TreatmentPlansMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n── Плани лікування ────────────────────");
        Console.WriteLine("1. Показати всі плани");
        Console.WriteLine("2. Додати план лікування");
        Console.WriteLine("3. Плани пацієнта");
        Console.WriteLine("4. Активувати план");
        Console.WriteLine("5. Завершити план");
        Console.WriteLine("6. Скасувати план");
        Console.WriteLine("7. Інформація про тип TreatmentPlan");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            TreatmentPlan[] plans = c.TreatmentPlans.GetAll();
            if (plans.Length == 0)
            {
                Console.WriteLine("Планів лікування немає.");
            }
            else
            {
                for (int i = 0; i < plans.Length; i++)
                {
                    Console.WriteLine(plans[i]);
                }
            }
        }
        else if (choice == "2")
        {
            TreatmentPlan plan = FormBuilder.Build<TreatmentPlan>();
            if (c.TreatmentPlans.Add(plan))
            {
                Console.WriteLine("План лікування додано.");
                c.Logger.LogInfo($"Додано план лікування #{plan.Id} для пацієнта #{plan.PatientId}");
            }
        }
        else if (choice == "3")
        {
            Console.Write("ID пацієнта: ");
            if (int.TryParse(Console.ReadLine()!, out int pId))
            {
                TreatmentPlan[] plans = c.TreatmentPlans.GetByPatient(pId);
                if (plans.Length == 0)
                {
                    Console.WriteLine("Планів для цього пацієнта не знайдено.");
                }
                else
                {
                    for (int i = 0; i < plans.Length; i++)
                    {
                        Console.WriteLine(plans[i]);
                    }
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "4")
        {
            Console.Write("ID плану: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                TreatmentPlan? plan = c.TreatmentPlans.GetById(id);
                if (plan == null)
                {
                    Console.WriteLine("План не знайдено.");
                }
                else if (plan.Activate())
                {
                    Console.WriteLine("План активовано.");
                }
                else
                {
                    Console.WriteLine($"Неможливо активувати план (поточний статус: {plan.Status}).");
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "5")
        {
            Console.Write("ID плану: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                if (c.TreatmentPlans.Complete(id))
                {
                    Console.WriteLine("План завершено.");
                }
                else
                {
                    Console.WriteLine("Не вдалося завершити план (не знайдено або вже не активний).");
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "6")
        {
            Console.Write("ID плану: ");
            if (int.TryParse(Console.ReadLine()!, out int id))
            {
                TreatmentPlan? plan = c.TreatmentPlans.GetById(id);
                if (plan == null)
                {
                    Console.WriteLine("План не знайдено.");
                }
                else if (plan.Cancel())
                {
                    Console.WriteLine("План скасовано.");
                }
                else
                {
                    Console.WriteLine($"Неможливо скасувати план (поточний статус: {plan.Status}).");
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "7")
        {
            ModelValidator.PrintInfo(typeof(TreatmentPlan));
        }
        else if (choice == "0") break;
    }
}

void FilesMenu(Clinic c)
{
    while (true)
    {
        Console.WriteLine("\n── Файли ───────────────────────────────");
        Console.WriteLine("1. Останні рядки лога");
        Console.WriteLine("2. Очистити лог");
        Console.WriteLine("3. Експортувати всі звіти");
        Console.WriteLine("4. Імпорт пацієнтів з CSV");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            Console.Write("Скільки рядків показати: ");
            if (int.TryParse(Console.ReadLine()!, out int n))
            {
                string[] lines = c.Logger.GetLastLines(n);
                if (lines.Length == 0)
                {
                    Console.WriteLine("Лог порожній або файл не знайдено.");
                }
                else
                {
                    for (int i = 0; i < lines.Length; i++)
                    {
                        Console.WriteLine(lines[i]);
                    }
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                c.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "2")
        {
            c.Logger.Clear();
            Console.WriteLine("Лог очищено.");
        }
        else if (choice == "3")
        {
            string[] paths = c.Exporter.ExportAll();
            Console.WriteLine("Створено файли звітів:");
            for (int i = 0; i < paths.Length; i++)
            {
                Console.WriteLine($"  {paths[i]}");
            }
            c.Logger.LogInfo($"Експортовано {paths.Length} звітів");
        }
        else if (choice == "4")
        {
            Console.Write("Шлях до CSV-файлу: ");
            string filePath = Console.ReadLine() ?? "";
            ImportResult result = CsvImporter.ImportPatients(c, filePath);
            result.Print();
            c.Logger.LogInfo($"Імпорт CSV ({filePath}): імпортовано {result.Imported}, пропущено {result.Skipped}");
        }
        else if (choice == "0") break;
    }
}

void ReportsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n── Звіти ───────────────────────");
        Console.WriteLine("1. Спеціальності");
        Console.WriteLine("2. Найзавантаженіший лікар");
        Console.WriteLine("3. Пацієнти з кількома візитами");
        Console.WriteLine("4. Топ-3 лікарів за виручкою");
        Console.WriteLine("5. Чи є термінові записи");
        Console.WriteLine("6. Активні спеціальності");
        Console.WriteLine("7. Виручка по місяцях");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            foreach (SpecialityReport report in clinic.Reports.GetSpecialityStats())
            {
                Console.WriteLine(report);
            }
        }
        else if (choice == "2")
        {
            string? busiest = clinic.Reports.FindBusiestDoctorName();
            Console.WriteLine(busiest ?? "немає лікарів");
        }
        else if (choice == "3")
        {
            Console.Write("Мінімальна кількість візитів: ");
            if (int.TryParse(Console.ReadLine()!, out int minVisits))
            {
                foreach (string name in clinic.Reports.GetPatientsWithMultipleVisits(minVisits))
                {
                    Console.WriteLine(name);
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                clinic.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "4")
        {
            int rank = 1;
            foreach (DoctorStats doc in clinic.Reports.GetTopEarners(3))
            {
                Console.WriteLine($"{rank++}. {doc.FullName} — {doc.TotalRevenue:F2} грн");
            }
        }
        else if (choice == "5")
        {
            Console.WriteLine(clinic.Reports.HasAnyUrgentAppointments() ? "Так" : "Ні");
        }
        else if (choice == "6")
        {
            foreach (Speciality spec in clinic.Reports.GetActiveSpecialities())
            {
                Console.WriteLine(ClinicFormatter.FormatSpeciality(spec));
            }
        }
        else if (choice == "7")
        {
            foreach (var item in clinic.Reports.GetMonthlyRevenue())
            {
                Console.WriteLine($"{item.Year}/{item.Month:D2} — {item.Total:F2} грн");
            }
        }
        else if (choice == "0") break;
    }
}

void FunctionalMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n── Фільтри ─────────────────────");
        Console.WriteLine("1. Неоплачені прийоми та сума");
        Console.WriteLine("2. Майбутні записи дорожчі за N грн");
        Console.WriteLine("3. Повнолітні пацієнти");
        Console.WriteLine("4. Лікарі з хоч одним записом");
        Console.WriteLine("5. Термінові і майбутні");
        Console.WriteLine("6. Термінові або прострочені");
        Console.WriteLine("7. Дві дії над кожним записом (Combine)");
        Console.WriteLine("8. Повний пайплайн (фільтр -> дія)");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine()!;
        if (choice == "1")
        {
            var unpaid = clinic.Appointments.GetAll().Unpaid().ToArray();
            foreach (var a in unpaid)
            {
                Console.WriteLine(a);
            }
            Console.WriteLine($"Загальна сума: {unpaid.TotalCost():F2} грн");
        }
        else if (choice == "2")
        {
            Console.Write("Поріг, грн: ");
            if (decimal.TryParse(Console.ReadLine()!, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal minCost))
            {
                foreach (var a in clinic.Appointments.GetAll().Upcoming().CostAbove(minCost))
                {
                    Console.WriteLine(a);
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введено некоректне число.");
                clinic.Logger.LogWarning("Помилка введення: Введено некоректне число.");
            }
        }
        else if (choice == "3")
        {
            foreach (var p in clinic.Patients.GetAll().Adults())
            {
                Console.WriteLine(p);
            }
        }
        else if (choice == "4")
        {
            var allAppointments = clinic.Appointments.GetAll();
            foreach (var d in clinic.Doctors.GetAll().WithAppointments(allAppointments))
            {
                Console.WriteLine(d);
            }
        }
        else if (choice == "5")
        {
            var filter = new AppointmentFilter()
                .Add(a => a is UrgentAppointment)
                .And(a => a.Status == AppointmentStatus.Scheduled && a.DateTime > DateTime.Now);

            foreach (var a in filter.Apply(clinic.Appointments.GetAll()))
            {
                Console.WriteLine(a);
            }
        }
        else if (choice == "6")
        {
            var filter = new AppointmentFilter()
                .Add(a => a is UrgentAppointment)
                .Or(a => a.DateTime < DateTime.Now && !a.IsCancelled && !a.IsPaid);

            foreach (var a in filter.Apply(clinic.Appointments.GetAll()))
            {
                Console.WriteLine(a);
            }
        }
        else if (choice == "7")
        {
            var processor = new AppointmentProcessor()
                .Combine(
                    a => Console.WriteLine(a),
                    a => clinic.Logger.LogInfo($"Оброблено запис #{a.Id}: {a.GetDescription()}")
                );

            processor.Execute(clinic.Appointments.GetAll());
        }
        else if (choice == "8")
        {
            clinic.Pipeline.Reset();
            int count = clinic.Pipeline
                .Filter(a => !a.IsPaid && !a.IsCancelled)
                .Filter(a => a.Status == AppointmentStatus.Scheduled && a.DateTime > DateTime.Now)
                .Then(a => Console.WriteLine(a))
                .Execute(clinic.Appointments.GetAll());

            Console.WriteLine($"Оброблено: {count} записів.");
        }
        else if (choice == "0") break;
    }
}

static void OnAppointmentBookedConsole(object? sender, AppointmentEventArgs e)
{
    Console.WriteLine($"[EVENT] Запис #{e.AppointmentId} створено: пацієнт #{e.PatientId} → лікар #{e.DoctorId}, {e.ScheduledAt:dd.MM.yyyy HH:mm}");
}