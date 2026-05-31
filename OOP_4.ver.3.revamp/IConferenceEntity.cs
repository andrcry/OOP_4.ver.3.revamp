namespace Lab4_Version3
{
    public interface IConferenceEntity
    {
        void UpdateStatus(string newStatus);
        bool CheckCriteria();
        void InitiateCommunication();
    }
}