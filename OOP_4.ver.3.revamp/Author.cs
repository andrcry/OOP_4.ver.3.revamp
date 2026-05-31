using Lab4_Version3;
using System;
using System.Net.NetworkInformation;
using System.Xml.Linq;

namespace Lab4_Version3
{
    public class Author : ConferenceObject
    {
        private string _role = "Учасник конференції, який готує і подає наукову доповідь";
        private string _degree;
        private string _paperTopic;
        private int _paperPages;

        public Author(int id, string fullName, string status, DateTime submissionDate, string degree, string paperTopic, int paperPages)
            : base(id, fullName, status, submissionDate)
        {
            _degree = degree;
            _paperTopic = paperTopic;
            _paperPages = paperPages;
        }

        public string Role { get => _role; }
        public string Degree { get => _degree; set => _degree = value; }
        public string PaperTopic { get => _paperTopic; set => _paperTopic = value; }
        public int PaperPages { get => _paperPages; set => _paperPages = value; }

        // Дедлайн прибрано звідси
        public void SubmitPaper(Service service)
        {
            service.PrintMessage($"Автор {Name} відправляє доповідь на тему '{_paperTopic}'...");
        }

        public void MakeCorrections(Service service) => service.PrintMessage($"{Name} вносить правки. Тепер форматування відповідає вимогам.");

        public void ReceiveReview(bool isPositive, Service service)
        {
            string res = isPositive ? "Позитивна" : "Негативна";
            service.PrintMessage($"Автор {Name} ознайомився з рецензією: {res}");
        }

        public double CalculateFee()
        {
            double baseFee = 800;
            if (Status.ToLower() == "студент") return baseFee * 0.5;
            if (Status.ToLower() == "аспірант") return baseFee * 0.8;
            if (Status.ToLower() == "викладач") return 0;
            return baseFee;
        }
    }
}