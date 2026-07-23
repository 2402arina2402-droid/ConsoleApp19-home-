using System.Text.Json;
namespace ConsoleApp19_home_
{
internal class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("How many users do you want to load? ");
        int count = int.Parse(Console.ReadLine());

        int cores = Environment.ProcessorCount;
        Console.WriteLine($"Processor cores: {cores}");

        Task<List<User>>[] tasks = new Task<List<User>>[cores];

        int usersPerCore = count / cores;
        int remainder = count % cores;

        for (int i = 0; i < cores; i++)
        {
            int currentCount = usersPerCore;

            if (i < remainder)
                currentCount++;

            tasks[i] = LoadUsersAsync(currentCount);
        }

        List<User> allUsers = new List<User>();

        List<User>[] results = await Task.WhenAll(tasks);

        foreach (var list in results)
        {
            allUsers.AddRange(list);
        }

        Console.WriteLine("\nUsers:\n");

        foreach (var user in allUsers)
        {
            Console.WriteLine($"Name: {user.FirstName} {user.LastName}");
            Console.WriteLine($"Email: {user.Email}");
            Console.WriteLine();
        }
    }

    static async Task<List<User>> LoadUsersAsync(int count)
    {
        HttpClient client = new HttpClient();

        List<User> users = new List<User>();

        for (int i = 0; i < count; i++)
        {
            string json = await client.GetStringAsync("https://randomuser.me/api/");

            ApiResponse response = JsonSerializer.Deserialize<ApiResponse>(json);

            Result result = response.results[0];

            User user = new User();

            user.FirstName = result.name.first;
            user.LastName = result.name.last;
            user.Email = result.email;

            users.Add(user);
        }

        return users;
    }
}

class User
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }
}

class ApiResponse
{
    public List<Result> results { get; set; }
}

class Result
{
    public Name name { get; set; }

    public string email { get; set; }
}

class Name
{
    public string first { get; set; }

    public string last { get; set; }
}
}
