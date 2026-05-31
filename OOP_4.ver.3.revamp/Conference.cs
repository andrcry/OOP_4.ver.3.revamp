using Lab4_Version3;
using System;
using System.Net.NetworkInformation;

namespace Lab4_Version3
{
    public class Conference : ConferenceObject
    {
        // ЗАУВАЖЕННЯ 2: Робимо поле суворо приватним
        private string _role = "Захід для представлення наукових доповідей";

        private string _location;
        private string[] _topics;
        private DateTime _deadline;

        public Conference(int id, string name, string status, DateTime date, string location, string[] topics, DateTime deadline)
            : base(id, name, status, date)
        {
            _location = location;
            _topics = topics;
            _deadline = deadline;
        }

        public string Role { get => _role; }
        public string Location { get => _location; set => _location = value; }
        public string[] Topics { get => _topics; set => _topics = value; }
        public DateTime Deadline { get => _deadline; set => _deadline = value; }

        public bool CheckTopicMatch(string authorTopic)
        {
            string lowerTopic = authorTopic.ToLower();
            foreach (var topic in _topics)
            {
                if (lowerTopic.Contains(topic.ToLower())) return true;
            }
            return false;
        }

        public bool RegisterParticipant(Author author, Service service)
        {
            if (Status.ToLower() != "активна")
            {
                service.PrintMessage("Умова не виконана: Прийом закрито (Конференція в архіві).");
                return false;
            }
            service.PrintMessage($"Учасника {author.Name} успішно зареєстровано.");
            return true;
        }

        // ЗАУВАЖЕННЯ 3: Перевірка дедлайну перенесена сюди з Автора!
        public bool ReceivePaper(Author author, Service service)
        {
            // 1. Перевірка дедлайну
            if (author.Date > _deadline)
            {
                service.PrintMessage("Умова не виконана: Пропущено дедлайн подачі!");
                return false;
            }

            // 2. Перевірка теми
            if (!CheckTopicMatch(author.PaperTopic))
            {
                service.PrintMessage("Умова не виконана: Тема доповіді НЕ відповідає напрямкам конференції.");
                return false;
            }

            service.PrintMessage("Доповідь отримана. Дедлайн дотримано, тема відповідає напрямку.");
            return true;
        }

        public bool ReviewPaper(Author author, Service service)
        {
            service.PrintMessage("Проводиться рецензування доповіді...");
            bool isPositive = new Random().Next(1, 100) > 20;
            return isPositive;
        }

        public void AcceptPaper(Author author, bool isReviewPositive, Service service)
        {
            if (isReviewPositive)
                service.PrintMessage($"Доповідь автора {author.Name} ПРИЙНЯТА для виступу.");
            else
                RejectPaper(author, service);
        }

        public void RejectPaper(Author author, Service service)
        {
            service.PrintMessage($"Доповідь автора {author.Name} ВІДХИЛЕНА через негативну рецензію.");
        }

        public void PrintPaper(Author author, bool isAccepted, Service service)
        {
            if (isAccepted)
                service.PrintMessage($"Доповідь '{author.PaperTopic}' відправлено до друку у збірник.");
        }
    }
}