using System;

namespace Lab4_Version3
{
    // ЗМІНА: Забрали abstract, додали реалізацію інтерфейсу
    public class ConferenceObject : IConferenceEntity
    {
        private int _id;
        private string _name;
        private string _status;
        private DateTime _date;

        protected ConferenceObject(int id, string name, string status, DateTime date)
        {
            _id = id;
            _name = name;
            _status = status;
            _date = date;
        }

        public int Id { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value; }
        public string Status { get => _status; set => _status = value; }
        public DateTime Date { get => _date; set => _date = value; }

        // Реалізація методів інтерфейсу
        public virtual void UpdateStatus(string newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"[Система] Статус '{Name}' оновлено на: {Status}");
        }

        public virtual bool CheckCriteria()
        {
            return true;
        }

        public virtual void InitiateCommunication()
        {
            Console.WriteLine($"[Система] Ініційовано комунікацію з '{Name}'.");
        }
    }
}