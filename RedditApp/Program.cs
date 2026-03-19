using RedditApp.Helpers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace RedditApp
{
    public class Post
    {
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public string Name { get; set; } = "";
        public DateTime CreatedUtc { get; set; }
        public int Score { get; set; }
    }

    public class Program
    {
        static string client_ID = "CLIENT_ID";
        static string client_secret = "CLIENT_SECRET";
        static string username = "USERNAME";
        static string password = "PASSWORD";

        static string subreddit = "r/AI_Agents";

        static List<string> Keywords = new()
        {
            "agent",
            "llm",
            "ai",
            "ml",
            "project"
        };

        static async Task<string> GetAccessToken(bool demo)
        {
            if (demo)
                return "xxxx";

            using var client = new HttpClient();

            var auth = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{client_ID}:{client_secret}")
            );

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);

            client.DefaultRequestHeaders.Add("User-Agent", "RedditScannerBot/1.0");

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                {"grant_type","password"},
                {"username",username},
                {"password",password}
            });

            var res = await client.PostAsync(
                "https://www.reddit.com/api/v1/access_token",
                content
            );

            var json = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            return doc.RootElement.GetProperty("access_token").GetString()!;
        }

        static async Task<List<Post>> GetRecentPosts(bool demo, string token)
        {
            if (demo)
                return new List<Post>() 
                {
                    new Post() { CreatedUtc = DateTime.Now, Title = "Hello1", Name = "MyName1", Body = "agent agent Body1 Body1 Body1 Body1 Body1 Body1 Body1 Body1 Body1 Body1 Body1 Body1", Score = 10 },
                    new Post() { CreatedUtc = DateTime.Now, Title = "Hello2", Name = "MyName2", Body = "ai Body2 Body2 Body2 Body2 Body2 Body2 Body2 Body2 Body2 Body2 Body2 Body2", Score = 5 },
                    new Post() { CreatedUtc = DateTime.Now, Title = "Hello3", Name = "MyName3", Body = "project project project Body3 Body3 Body3 Body3 Body3 Body3 Body3 Body3 Body3 Body3 Body3 Body3", Score = 15 }
                };

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            client.DefaultRequestHeaders.Add("User-Agent", "RedditScannerBot/1.0");

            var res = await client.GetStringAsync(
                $"https://oauth.reddit.com/r/{subreddit}/new?limit=50"
            );

            using var doc = JsonDocument.Parse(res);

            var posts = new List<Post>();

            var children = doc.RootElement.GetProperty("data").GetProperty("children").EnumerateArray();

            foreach (var child in children)
            {
                var data = child.GetProperty("data");

                posts.Add(new Post
                {
                    Title = data.GetProperty("title").GetString() ?? "",
                    Body = data.GetProperty("selftext").GetString() ?? "",
                    Name = data.GetProperty("name").GetString() ?? "",
                    CreatedUtc = DateTimeOffset
                        .FromUnixTimeSeconds((long)data.GetProperty("created_utc").GetDouble())
                        .UtcDateTime
                });
            }

            var recent_posts = posts
                .Where(p => DateTime.UtcNow - p.CreatedUtc < TimeSpan.FromMinutes(30))
                .Select(p =>
                {
                    p.Score = ScorePost(p.Title + " " + p.Body);
                    return p;
                })
                .OrderByDescending(p => p.Score)
                .Take(10)
                .ToList();

            return recent_posts;
        }

        static int ScorePost(string text)
        {
            int score = 0;

            foreach (var keyword in Keywords)
            {
                if (Regex.IsMatch(text, keyword, RegexOptions.IgnoreCase))
                    score += 5;
            }

            return score;
        }

        static async Task PostComment(bool demo, string token, string parentId, string comment)
        {
            if (demo)
                return;

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            client.DefaultRequestHeaders.Add("User-Agent", "RedditScannerBot/1.0");

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                {"thing_id", parentId},
                {"text", comment}
            });

            await client.PostAsync(
                "https://oauth.reddit.com/api/comment",
                content
            );
        }

        [STAThread]
        public static async Task Main()
        {
            Application.EnableVisualStyles();

            var demo = true;

            var token = await GetAccessToken(demo);

            var recent_posts = await GetRecentPosts(demo, token);

            var  ok = "";

            while (ok == "")
            {
                Console.Clear();
                Console.WriteLine("\nTop Matches:\n");

                for (int i = 0; i < 10; i++)
                {
                    if (i >= recent_posts.Count)
                        break;

                    Console.WriteLine($"{i + 1}) (Score {recent_posts[i].Score}) {recent_posts[i].Title}");
                }
                
                Console.Write("\nPick a post: ");

                string s = Console.ReadLine() ?? "1";

                if (!"0123456789".Contains(s))
                    break;

                int index = int.Parse(s) - 1;

                var selected = recent_posts[index];

                Console.WriteLine("\n-----------------------------------");
                Console.WriteLine(selected.Title);            
                Console.WriteLine(selected.Body);

                Console.Write("\nEnter comment: ");
                string comment = "";

                using (var dialog = new InputDialog("Enter your name:"))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                        comment = dialog.InputText;
                    else
                        comment = "b";
                }

                if (comment == "b")
                    continue;

                await PostComment(demo, token, selected.Name, comment);

                Console.WriteLine("\n✅ Comment posted!");
                Console.ReadLine();
            }
        }
    }
}