namespace PT.Tools.Save.Services
{
    public interface ISaveService
    {
        public void Save(SaveData saveData);
        public SaveData Load();
    }
}