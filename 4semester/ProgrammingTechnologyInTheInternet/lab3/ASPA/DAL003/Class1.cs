using System.Linq;
using System.Text.Json;

namespace DAL003
{
    public class Class1
    {
       
    }

    public interface IRepository : IDisposable
    {
        string BasePath { get; }
        Celebrity[] getAllCelebrities();
        Celebrity? getCelebrityById(int id);
        Celebrity[] getCelebritiesBySurname(string surname);
        string? getPhotoPathById(int id);



    }

    public class Repository : IRepository
    {
        public static string JSONFileName { get; set; } = "Celebrities.json";
        public string BasePath { get; set; }
        private Celebrity[] celebrities;

        public Repository(string basePath)
        {
            BasePath = basePath;
            string JSONFilePath = Path.Combine(basePath, JSONFileName); 
            
            if (!File.Exists(JSONFilePath))
            {
                throw new FileNotFoundException($"Не найдено {JSONFilePath}");
            }
            string jsonData = File.ReadAllText(JSONFilePath);
            celebrities = JsonSerializer.Deserialize<Celebrity[]>(jsonData) ?? throw new InvalidOperationException();
       

        }
        public Celebrity[] getAllCelebrities()
        {
            
            return celebrities;
        }

        public Celebrity? getCelebrityById(int id)
        {
            return celebrities.FirstOrDefault(c => c.Id == id);
        }

        public Celebrity[] getCelebritiesBySurname(string surname)
        {
            return celebrities.Where(c => c.Surname.Equals(surname, StringComparison.OrdinalIgnoreCase)).ToArray();
        }

        public string? getPhotoPathById(int id)
        {
            Celebrity? celebrity = getCelebrityById(id);
            return celebrity?.PhotoPath;
        }

        public static IRepository Create(string basePath)
        {
            return new Repository(basePath);
        }
        public void Dispose()
        {

        }
    }
    public record Celebrity (int Id, string Firstname, string Surname, string PhotoPath);
}
