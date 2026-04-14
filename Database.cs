using Npgsql;

namespace adonet_practice;

internal abstract class Database : IAsyncDisposable {
    private string CONNECTION_STRING { get; init; }
    protected NpgsqlDataSource dataSource { get; init; }

    protected Database(string connString) {
        CONNECTION_STRING = connString;
        dataSource = NpgsqlDataSource.Create(this.CONNECTION_STRING);
    }

    public async ValueTask DisposeAsync() {
        await dataSource.DisposeAsync();
    }
}
