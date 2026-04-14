using Microsoft.Extensions.Configuration;

namespace adonet_practice;

internal class Program {
    static async Task Main(string[] args) {

        // get connection string from user-secrets
        var config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();
        string connectionString = config.GetConnectionString("PostgreSQL")!;

        // create habits db connection
        HabitTrackerDatabase db = new(connectionString);

        // tests
        await Test_GetAllHabits(db);
    }

    static async Task Test_GetAllHabits(HabitTrackerDatabase db) {
        Habit habit1 = new() {
            Name = "Programming",
            Description = "Set aside time to program a few times a week.",
            Type = HabitType.Productive
        };
        Habit habit2 = new() {
            Name = "Exercise",
            Description = "Go on at least one 1-hour walk every weekend.",
            Type = HabitType.Health
        };
        Habit habit3 = new() {
            Name = "Meditation",
            Description = "Spend 10 minutes each day meditating.",
            Type = HabitType.Mental
        };

        int numRows = await db.CreateHabit(habit1);
        Console.WriteLine(numRows);

        numRows = await db.CreateHabit(habit2);
        Console.WriteLine(numRows);

        numRows = await db.CreateHabit(habit3);
        Console.WriteLine(numRows);

        // get all habits
        List<Habit> habits = await db.GetAllHabits();
        foreach (Habit h in habits) {
            Console.WriteLine(h);
        }

        // delete all habits
        foreach (Habit h in habits) {
            Console.WriteLine(await db.DeleteHabitById(h.ID));
        }
    }
}
