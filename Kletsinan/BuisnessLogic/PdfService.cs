using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using Kletsinan.EnumModel;
using Kletsinan.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Kletsinan.BuisnessLogic
{
    public class PdfService
    {
        private readonly DbContextKletsinan _context;
        private readonly DoctorService _contentDoctor;
        public PdfService(DbContextKletsinan context, DoctorService contentDoctor)
        {
            _context = context;
            _contentDoctor = contentDoctor;
            QuestPDF.Settings.License = LicenseType.Community;
            
        }

        public byte[] GenerateAndSavePdf(long appointmentId)
        {
            var record = _contentDoctor.GetFullRecord(appointmentId);
            if (record == null) throw new Exception("MedicalRecord not found");

            string targetDocName = $"MedRecord_{record.MedicalRecordId}.pdf";

            var existing = _context.Documents
                .FirstOrDefault(x => x.NameDoc == targetDocName && x.DocumentType == "MedicalRecord");

            var pdfBytes = GenerateMedicalRecordPdf(record);

            if (existing != null)
            {
                existing.Content = pdfBytes;
                existing.CreatedAt = DateTime.Now;

                existing.DoctorId = record.DoctorId;

                _context.SaveChanges();
            }
            else
            {
                var document = new Documents
                {
                    DocumentType = "MedicalRecord",
                    NameDoc = targetDocName,
                    Content = pdfBytes,
                    CreatedAt = DateTime.Now,
                    PatientId = record.MedCard?.PatientId, 
                    DoctorId = record.DoctorId,
                    MedCardId = record.MedCardId
                };
                _context.Documents.Add(document);
                _context.SaveChanges();
            }

            return pdfBytes;
        }
        public byte[] GenerateMedicalRecordPdf(MedicalRecord record)
        {
            string GetContent(RecordType type) => record.Details?.FirstOrDefault(x => x.Type == type)?.Content ?? "Не заполнено";

            var serviceConclusion = record.Details?.FirstOrDefault(x => (int)x.Type == 100)?.Content;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10).LineHeight(1.2f).Color(Colors.Black));
                    page.Margin(40);

                    page.Content().Column(col =>
                    {
                        col.Item().AlignCenter().Column(headerCol =>
                        {
                            headerCol.Item().Text("Государственное бюджетное учреждение здравоохранения").FontSize(9).Light().AlignCenter();
                            headerCol.Item().Text("\"Челябинская областная клиническая больница\"").FontSize(10).Bold().AlignCenter();
                            headerCol.Item().Text("Россия, обл. Челябинская, г. Челябинск, ул. Придуманная").FontSize(8).Light().AlignCenter();
                        });

                        col.Item().PaddingVertical(8).LineHorizontal(0.5f);

                        col.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Column(pCol =>
                            {
                                pCol.Item().Text(t => {
                                    t.Span("Пациент: ").Bold();
                                    t.Span($"{record.MedCard?.Patients?.LastNameP} {record.MedCard?.Patients?.FirstNameP}");
                                });
                                pCol.Item().Text(t => {
                                    t.Span("Дата приёма: ").Bold();
                                    t.Span($"{record.CreatedAt:dd.MM.yyyy HH:mm}");
                                });
                            });

                            row.ConstantItem(180).Column(rCol =>
                            {
                                rCol.Item().Text(t => {
                                    t.Span("Номер карты: ").Bold();
                                    t.Span($"{record.MedCardId}");
                                });
                                rCol.Item().Text(t => {
                                    t.Span("Статус записи: ").Bold();
                                    t.Span(string.IsNullOrEmpty(serviceConclusion) ? "Первичный приём" : "Выполнение назначения");
                                });
                            });
                        });

                        col.Item().PaddingBottom(15).LineHorizontal(1f);

                        col.Item().PaddingBottom(15).AlignCenter().Column(titleCol =>
                        {
                            if (!string.IsNullOrEmpty(serviceConclusion))
                            {
                                titleCol.Item().Text("ПРОТОКОЛ ВЫПОЛНЕНИЯ МЕДИЦИНСКОЙ УСЛУГИ / ИССЛЕДОВАНИЯ")
                                    .FontSize(12).Bold().AlignCenter();
                            }
                            else
                            {
                                titleCol.Item().Text("Первичный прием (осмотр, консультация) врача")
                                    .FontSize(12).Bold().AlignCenter();
                            }

                            titleCol.Item().Text($"Врач: {record.Doctor?.LastNameD} (Специализация: {record.Doctor?.Specialization})")
                                .FontSize(9.5f).Italic().AlignCenter();
                        });

                        void RenderMedicalSection(string title, string content)
                        {
                            col.Item().PaddingBottom(8).Column(sCol =>
                            {
                                sCol.Item().Text(title).Bold().FontSize(10);
                                sCol.Item().PaddingLeft(4).Text(content).FontSize(9.5f).Justify();
                            });
                        }

                        RenderMedicalSection("Жалобы при обращении:", record.Complaints);

                        RenderMedicalSection("Анамнез заболевания и жизни (An. morbi / An. vitae):", GetContent(RecordType.Anamnesis));

                        RenderMedicalSection("Объективный статус пациента:", GetContent(RecordType.ObjectiveStatus));

                        if (record.Diagnoses != null && record.Diagnoses.Any())
                        {
                            col.Item().PaddingBottom(8).Column(diagCol =>
                            {
                                diagCol.Item().Text("Установленный диагноз:").Bold().FontSize(10);
                                foreach (var d in record.Diagnoses)
                                {
                                    diagCol.Item().PaddingLeft(4).Text($"• {d.Diagnosis.Code} — {d.Diagnosis.Name}").FontSize(9.5f);
                                }
                            });
                        }

                        if (!string.IsNullOrEmpty(serviceConclusion))
                        {
                            col.Item().PaddingBottom(10).Background(Colors.Grey.Lighten4).Padding(8).Column(serviceCol =>
                            {
                                serviceCol.Item().Text("ДАННЫЕ ВЫПОЛНЕННОГО ИССЛЕДОВАНИЯ / МАНИПУЛЯЦИИ:").Bold().FontSize(10);
                                serviceCol.Item().PaddingTop(4).Text(serviceConclusion).FontSize(9.5f).Italic();
                            });
                        }

                        RenderMedicalSection("Рекомендации специалиста:", GetContent(RecordType.Recommendations));

                        RenderMedicalSection("Назначенное лечение:", GetContent(RecordType.Treatment));

                        col.Item().PaddingTop(40).Row(row =>
                        {
                            row.RelativeItem().Text($"Подпись врача: ____________________ ({record.Doctor?.LastNameD})").FontSize(9.5f);
                            row.RelativeItem().Text("М.П. учреждения").AlignRight().FontSize(9f);
                        });
                    });
                });
            }).GeneratePdf();
        }

        public PrescriptionPdfModel GetPrescriptionPdfModel(long appointmentId)
        {
            var appointment = _context.Appointments
                .Include(x => x.Doctors)
                .Include(x => x.Patients)
                .FirstOrDefault(x => x.AppointmentsId == appointmentId);

            if (appointment == null)
                return null;

            var record = _context.MedicalRecord
                .FirstOrDefault(x => x.AppointmentId == appointmentId);

            if (record == null)
                return null;

            var prescriptions = _context.Prescription.Include(x => x.Medication)
                .Where(x => x.MedicalRecordId == record.MedicalRecordId)
                .Select(x => new PrescriptionModel
                {
                    MedicationName = x.Medication.Name,
                    Dosage = x.Dosage,
                    Frequency = x.Frequency,
                    Duration = x.Duration,
                    Comment = x.Comment
                })
                .ToList();

            return new PrescriptionPdfModel
            {
                PatientName =
                    $"{appointment.Patients.LastNameP} " +
                    $"{appointment.Patients.FirstNameP}",

                DoctorName =
                    $"{appointment.Doctors.LastNameD} " +
                    $"{appointment.Doctors.FirstNameD}",

                AppointmentDate = appointment.DataAppointment,

                Prescriptions = prescriptions
            };
        }

        public byte[] GeneratePrescriptionPdf(long appointmentId)
        {
            var model = GetPrescriptionPdfModel(appointmentId);

            if (model == null)
                throw new Exception("Назначения не найдены");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.DefaultTextStyle(x =>
                        x.FontFamily("Arial")
                         .FontSize(12));

                    page.Header()
                        .Column(col =>
                        {
                            col.Item()
                                .Text("ЛИСТ НАЗНАЧЕНИЙ")
                                .Bold()
                                .FontSize(18)
                                .AlignCenter();

                            col.Item().PaddingTop(10);

                            col.Item().Text(
                                $"Пациент: {model.PatientName}");

                            col.Item().Text(
                                $"Врач: {model.DoctorName}");

                            col.Item().Text(
                                $"Дата приёма: {model.AppointmentDate:dd.MM.yyyy HH:mm}");
                        });

                    page.Content()
                        .PaddingTop(25)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Border(1).Padding(5)
                                    .Text("Препарат").Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Text("Дозировка").Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Text("Частота").Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Text("Длительность").Bold();

                                header.Cell().Border(1).Padding(5)
                                    .Text("Комментарий").Bold();
                            });

                            foreach (var p in model.Prescriptions)
                            {
                                table.Cell().Border(1).Padding(5)
                                    .Text(p.MedicationName ?? "-");

                                table.Cell().Border(1).Padding(5)
                                    .Text(p.Dosage ?? "-");

                                table.Cell().Border(1).Padding(5)
                                    .Text(p.Frequency ?? "-");

                                table.Cell().Border(1).Padding(5)
                                    .Text(p.Duration ?? "-");

                                table.Cell().Border(1).Padding(5)
                                    .Text(p.Comment ?? "-");
                            }
                        });

                    page.Footer()
                        .PaddingTop(30)
                        .AlignRight()
                        .Text(text =>
                        {
                            text.Span("Подпись врача: ");
                            text.Span("________________");
                        });
                });
            })
            .GeneratePdf();
        }

        public byte[] GenerateLabProtocolPdf(long trId)
        {
            var test = _context.TestResults
                .Include(x => x.Patients)
                .FirstOrDefault(x => x.TestResultsId == trId);

            if (test == null) throw new Exception("Назначение не найдено");

            return Document.Create(container => {
                container.Page(page => {
                    page.DefaultTextStyle(x => x.FontFamily("Arial"));
                    page.Margin(40);

                    page.Header().Text("НАПРАВЛЕНИЕ НА ИССЛЕДОВАНИЕ").Bold().FontSize(16).AlignCenter();

                    page.Content().PaddingTop(20).Column(col => {
                        col.Item().Text($"Анализ: {test.TestName}").Bold();
                        col.Item().Text($"Пациент: {test.Patients?.LastNameP} {test.Patients?.FirstNameP}");
                        col.Item().Text($"ID Направления: {test.LabTestId}");

                        col.Item().PaddingVertical(10).LineHorizontal(1);
                        col.Item().Text("Инструкция для лаборанта: проверить целостность пробирки.");
                    });
                });
            }).GeneratePdf();
        }
    }
}
