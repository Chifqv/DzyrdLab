using DzyrdLab.Models;
using System.Text.Json;

namespace DzyrdLab.Data
{
    public class PostRepository
    {
        private List<MaterialPost> posts;
        private readonly string _path = "Data/Posts.json";

        public PostRepository()
        {
            if (!File.Exists(_path))
            {
                File.WriteAllText(_path, "[]");
            }

            string jsonString = File.ReadAllText(_path);
            posts = JsonSerializer.Deserialize<List<MaterialPost>>(jsonString,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<MaterialPost>();
        }

        public List<MaterialPost> GetAll()
        {
            return posts;
        }

        public List<MaterialPost> GetPostsByAutor(string email)
        {
            return posts.Where(x => x.AuthorEmail == email).ToList();
        }

        public MaterialPost? TryGetById(string id)
        {
            return posts.FirstOrDefault(x => x.Id == id);
        }

        public string Create(string title, string description, string type, string grade,
            string topic, string authorEmail, string authorName, string fileName)
        {
            MaterialPost post = new MaterialPost
            {
                Title = title,
                Description = description ?? "",
                Type = type,
                Grade = grade,
                Topic = topic,
                AuthorEmail = authorEmail,
                AuthorName = authorName,
                FileName = fileName
            };
            posts.Add(post);
            Save();
            return post.Id;
        }

        public void Save(MaterialPost post)
        {
            int index = posts.FindIndex(n => n.Id == post.Id);
            if (index >= 0) posts[index] = post;
            Save();
        }

        private void Save()
        {
            string json = JsonSerializer.Serialize(posts, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_path, json);
        }
    }
}