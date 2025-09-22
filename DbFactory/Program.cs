using CassandraExtCm.Connections;
using CommonDb.Connections;
using CommonDb.DbCommands;

namespace DbFactory;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        // await RunCassandraExample();
    }

    [Obsolete("Obsolete")]
    public static async Task RunCassandraExample()
    {
        var cassandraOptions = new CassandraNpOnConnectOptions()
            .SetContactAddresses<INpOnDbDriver>(["127.0.0.1"])?
            .SetConnectionString("127.0.0.1:9042")
            .SetKeyspace<CassandraDriver>("sample_keyspace".ToLower());

        IDbDriverFactory factory = new DbDriverFactory(EDb.Cassandra, cassandraOptions!);
        // factory = (await factory.Reset(true)).WithDatabaseType(EDb.Cassandra).WithOption(cassandraOptions!).CreateConnections(3);
        var aliveConnections = factory.GetAliveConnectionNumbers;
        var listConnections = factory.GetAliveConnectionNumbers;
        await factory.OpenConnections(); 
        var firstConnection = factory.FirstValidConnection;
        if (firstConnection != null)
        {
            CancellationToken newToken = CancellationToken.None;
            await firstConnection?.Driver.ConnectAsync(newToken)!;
            INpOnDbCommand availableCommand = new NpOnDbCommand(EDb.Cassandra, "select * from sample_table limit 10");
            var availableResult = await firstConnection.Driver.Query(availableCommand);
            var af = availableResult.IsHasResult;
        }

        // var logger = new NullLogger<DbConnection<CassandraDriver>>(); 

        //// initializer option 1 
        // INpOnDbDriver driver = factory.CreateDriver(EDb.Cassandra, cassandraOptions);
        // await using (var connection = new NpOnDbConnection<CassandraDriver>(driver!))

        //// initializer option 2
        await using (var connection = new NpOnDbConnection<CassandraDriver>(cassandraOptions!))
        {
            CancellationToken token = CancellationToken.None;
            await connection.Driver.ConnectAsync(token);
            // await connection.OpenAsync();
            Console.WriteLine($"Successfully connected to {connection.Database} version {connection.ServerVersion}");

            INpOnDbCommand command = new NpOnDbCommand(EDb.Cassandra, "select * from sample_table limit 10");

            var a = await connection.Driver.Query(command);
        }
    }
}