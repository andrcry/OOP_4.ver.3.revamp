using System;

namespace Lab4_Version3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Service service = new Service();

            service.PrintMessage("=== СИСТЕМА УПРАВЛІННЯ КОНФЕРЕНЦІЄЮ (ВЕРСІЯ 3 - ІНТЕРФЕЙСИ) ===");

            string[] topics = { "штучний інтелект", "програмування", "кібербезпека", "c#" };
            Conference conference = new Conference(101, "ІТ Інновації 2026", "активна", new DateTime(2026, 5, 20), "Київ", topics, new DateTime(2026, 6, 15));

            service.PrintMessage("\n--- Введення даних автора ---");
            string firstName = service.ReadString("Введіть ім'я");
            string lastName = service.ReadString("Введіть прізвище");
            string degree = service.ReadString("Науковий ступінь (Бакалавр/Магістр)");
            string status = service.ReadString("Статус (Студент/Аспірант/Викладач)");
            string paperTopic = service.ReadString("Тема доповіді");
            int paperPages = service.ReadInt("Кількість сторінок");

            Author author = new Author(1, $"{firstName} {lastName}", status, DateTime.Now, degree, paperTopic, paperPages);

            service.PrintMessage("\n--- Демонстрація доступу через посилання на інтерфейс ---");
            IConferenceEntity authorEntity = author;
            IConferenceEntity conferenceEntity = conference;

            authorEntity.InitiateCommunication();
            conferenceEntity.InitiateCommunication();

            service.PrintMessage("\n--- Обробка заявки ---");
            author.SubmitPaper(service);

            if (conference.RegisterParticipant(author, service) &&
                conference.ReceivePaper(author, service) &&
                conferenceEntity.CheckCriteria())
            {
                author.MakeCorrections(service);

                // Рецензування відбувається вже без зайвих вкладених if
                bool reviewResult = conference.ReviewPaper(author, service);
                author.ReceiveReview(reviewResult, service);
                conference.AcceptPaper(author, reviewResult, service);
                conference.PrintPaper(author, reviewResult, service);

                // Залишається лише фінальна розвилка: позитивна чи негативна рецензія
                if (reviewResult)
                {
                    double fee = author.CalculateFee();
                    service.PrintMessage($"\n[Квитанція] До сплати за участь: {fee} грн.");
                    service.WriteToFile($"Учасник {author.Name} допущений. Сплачено: {fee} грн.");
                    authorEntity.UpdateStatus("Зареєстрований учасник");
                }
                else
                {
                    authorEntity.UpdateStatus("Відхилено");
                }
            }

            service.PrintMessage("\nРоботу програми завершено.");
        }
    }
}