using Npgsql;
using NpgsqlTypes;
using DbParams = System.Collections.Generic.Dictionary<string, (NpgsqlTypes.NpgsqlDbType, object)>;

namespace adonet_practice;

internal class HabitTrackerDatabase : Database {
    public HabitTrackerDatabase(string connString) : base(connString) { }

    public async Task<int> CreateHabit(string name, string description, HabitType type) {
        return await CreateHabit(new Habit {
            Name = name,
            Description = description,
            Type = type
        });
    }

    public async Task<int> CreateHabit(Habit habit) {
        string query = "INSERT INTO habits (name, description, type) " +
                       "VALUES (@name, @description, @type)";

        return await ExecNonQuery(query, new DbParams {
            { "name", (NpgsqlDbType.Text, habit.Name) },
            { "description", (NpgsqlDbType.Text, habit.Description) },
            { "type", (NpgsqlDbType.Integer,  (int)habit.Type) }
        });
    }

    // possible improvement: limiting number of records sent at a time by a batch size of
    // 100 - 1000 records to avoid locking up the table for too long + memory constraints
    public async Task<int> CreateHabits(List<Habit> habits) {
        string partialQuery = "INSERT INTO habits (name, description, type) VALUES ";
        var parameters = new DbParams();
        var valueClauses = new List<string>();

        for (int i = 0; i < habits.Count; i++) {
            valueClauses.Add($"(@name{i}, @description{i}, @type{i})");
            parameters[$"@name{i}"] = (NpgsqlDbType.Text, habits[i].Name);
            parameters[$"@description{i}"] = (NpgsqlDbType.Text, habits[i].Description);
            parameters[$"@type{i}"] = (NpgsqlDbType.Integer, habits[i].Type);
        }

        string query = partialQuery + string.Join(", ", valueClauses);
        return await ExecNonQuery(query, parameters);
    }

    public async Task<int> DeleteHabitById(uint habitId) {
        string query = "DELETE FROM habits WHERE id = @id";

        return await ExecNonQuery(query, new DbParams {
            { "id", (NpgsqlDbType.Integer, (int)habitId) }
        });
    }

    public async Task<int> UpdateHabit(Habit habit) {
        string query = "UPDATE habits SET name = @name, description = @description, type = @type " +
                       "WHERE id = @id";

        return await ExecNonQuery(query, new DbParams {
            { "id", (NpgsqlDbType.Integer, (int)habit.ID) },
            { "name", (NpgsqlDbType.Text, habit.Name) },
            { "description", (NpgsqlDbType.Text, habit.Description) },
            { "type", (NpgsqlDbType.Integer, (int)habit.Type) }
        });
    }

    public async Task<Habit> GetHabit(uint habitId) {
        string query = "SELECT * FROM habits WHERE id = @id";

        return await ExecAsyncReadHabit(query, new DbParams {
            { "id", (NpgsqlDbType.Integer, (int)habitId) }
        });
    }

    public async Task<List<Habit>> GetAllHabits() {
        string query = "SELECT * FROM habits";

        return await ExecAsyncReadHabits(query, null);
    }

    private NpgsqlCommand BuildCommand(
        string query,
        DbParams? parameters
    ) {
        var cmd = dataSource.CreateCommand(query);
        if (parameters != null) {
            foreach (var paramName in parameters.Keys) {
                var (dbType, value) = parameters[paramName];
                cmd.Parameters.Add(paramName, dbType).Value = value;
            }   
        }

        return cmd;
    }

    private Habit ReadHabitData(NpgsqlDataReader reader) {
        return new Habit {
            ID = (uint)reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.GetString(2),
            Type = (HabitType)reader.GetInt32(3)
        };
    }

    private async Task<Habit> ReadHabit(NpgsqlDataReader reader) {
        await reader.ReadAsync();
        return ReadHabitData(reader);
    }

    private async Task<List<Habit>> ReadHabits(NpgsqlDataReader reader) {
        List<Habit> habits = new();
        while (await reader.ReadAsync()) {
            Habit h = ReadHabitData(reader);
            habits.Add(h);
        }

        return habits;
    }

    private async Task<int> ExecNonQuery(
        string query,
        DbParams? parameters
    ) {
        await using var cmd = BuildCommand(query, parameters);
        return await cmd.ExecuteNonQueryAsync();
    }

    private async Task<Habit> ExecAsyncReadHabit(
        string query,
        DbParams? parameters
    ) {
        await using var cmd = BuildCommand(query, parameters);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await ReadHabit(reader);
    }

    private async Task<List<Habit>> ExecAsyncReadHabits(
        string query,
        DbParams? parameters
    ) {
        await using var cmd = BuildCommand(query, parameters);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await ReadHabits(reader);
    }
}
