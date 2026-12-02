using System;
using System.Threading.Tasks;
using Domain.Models;
using Infrastructure.Repositories;


            var doctorRepo = new DoctorRepository();
            var patientRepo = new PatientRepository();
            var appointmentRepo = new AppointmentRepository();

            Console.WriteLine("=== Системы управления больницей запущенна ===");

            while (true)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Посмотреть всех врачей");
                Console.WriteLine("2. Добавить врача");
                Console.WriteLine("3. Посмотреть всех пациентов");
                Console.WriteLine("4. Добавить пациента");
                Console.WriteLine("5. Посмотреть все записи на прием");
                Console.WriteLine("6. Добавить запись на прием");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");

                var choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        var doctors = await doctorRepo.GetAllDoctors();
                        Console.WriteLine("--- Список врачей ---");
                        foreach (var doc in doctors)
                        {
                            Console.WriteLine($"ID: {doc.Id} | Имя: {doc.Name} | Телефон: {doc.phone} | Специализация: {doc.Special}");
                        }
                        break;

                    case "2":
                        Console.Write("Введите имя врача: ");
                        var docName = Console.ReadLine();
                        Console.Write("Введите телефон врача: ");
                        var docPhone = Console.ReadLine();
                        Console.Write("Введите специализацию: ");
                        var docSpecial = Console.ReadLine();

                        var newDoctor = new Doctor
                        {
                            Name = docName,
                            phone = docPhone,
                            Special = docSpecial
                        };
                        await doctorRepo.AddDoctor(newDoctor);
                        Console.WriteLine("Врач успешно добавлен!");
                        break;

                    case "3":
                        var patients = await patientRepo.GetAllPatients();
                        Console.WriteLine("--- Список пациентов ---");
                        foreach (var pat in patients)
                        {
                            Console.WriteLine($"ID: {pat.Id} | Имя: {pat.Name} | Телефон: {pat.phone} | Диагноз: {pat.Diagnos}");
                        }
                        break;

                    case "4":
                        Console.Write("Введите имя пациента: ");
                        var patName = Console.ReadLine();
                        Console.Write("Введите телефон пациента: ");
                        var patPhone = Console.ReadLine();
                        Console.Write("Введите диагноз: ");
                        var patDiagnos = Console.ReadLine();

                        var newPatient = new Patients
                        {
                            Name = patName,
                            phone = patPhone,
                            Diagnos = patDiagnos
                        };
                        await patientRepo.AddPatient(newPatient);
                        Console.WriteLine("Пациент успешно добавлен!");
                        break;

                    case "5":
                        var appointments = await appointmentRepo.GetAllAppointments();
                        Console.WriteLine("--- Список записей ---");
                        foreach (var app in appointments)
                        {
                            Console.WriteLine($"ID: {app.Id} | Врач ID: {app.DoctorId} | Пациент ID: {app.PatientId} | Дата: {app.AppointmentTime}");
                        }
                        break;

                    case "6":
                        Console.Write("Введите ID врача: ");
                        int docId = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Введите ID пациента: ");
                        int patId = int.Parse(Console.ReadLine() ?? "0");

                        var newApp = new Appointment
                        {
                            DoctorId = docId,
                            PatientId = patId,
                            AppointmentTime = DateTime.Now.AddDays(1) // Пример: запись на завтра
                        };
                        await appointmentRepo.AddAppointment(newApp);
                        Console.WriteLine("Запись успешно создана!");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор, попробуйте снова.");
                        break;
                }
            }