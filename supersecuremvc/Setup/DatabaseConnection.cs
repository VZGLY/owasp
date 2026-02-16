using System.Security.Cryptography;
using Npgsql;
using supersecuremvc.Models;

namespace supersecuremvc.Setup;

public class DatabaseConnection
{
    // connect to a postgresql database on localhost 5435
    private string _connectionString = "Host=localhost;Port=5435;Username=app;Password=1234;Database=app";
    private string _currentCtf = "";

    private string _defaultUserTable = @"
        CREATE TABLE users
        (
            id SERIAL PRIMARY KEY,
            username VARCHAR(255) NOT NULL,
            password VARCHAR(255) NOT NULL,
            roles VARCHAR(255) NOT NULL,
            active BOOLEAN DEFAULT FALSE
        );";

    private TableData postTable = new TableData
    {
        CreateTableQuery = @"CREATE TABLE posts (
                    id SERIAL PRIMARY KEY,
                    title VARCHAR(255) NOT NULL,
                    content TEXT NOT NULL,
                    author VARCHAR(255) NOT NULL
                );",
        data = new List<string>
        {
            "INSERT INTO posts (title, content, author) VALUES ('First !!!!', 'On peut faire des posts maintenant !!!! ;)', 'admin');",
        }
    };

    private class TableData
    {
        public string CreateTableQuery { get; set; }
        public List<string> data { get; set; }
    }

    public DatabaseConnection()
    {
        // if there is a connection string in the environment variables, use it
        if (Environment.GetEnvironmentVariable("DATABASE_URL") != null)
        {
            _connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
        }
    }

    public UserModel GetUserByUsername(string username)
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT * FROM users WHERE username = @username", connection))
                {
                    command.Parameters.AddWithValue("username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserModel
                            {
                                Id = int.Parse(reader["id"].ToString()),
                                Username = reader["username"].ToString(),
                                Password = reader["password"].ToString(),
                                Roles = reader["roles"].ToString(),
                                Active = reader["active"].ToString() == "True" || reader["active"].ToString() == "true" || reader["active"].ToString() == "TRUE"
                            };
                        }
                    }
                }
            }
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public UserModel GetUserById(int Id)
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT * FROM users WHERE id = @id", connection))
                {
                    command.Parameters.AddWithValue("id", Id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserModel
                            {
                                Id = int.Parse(reader["id"].ToString()),
                                Username = reader["username"].ToString(),
                                Password = reader["password"].ToString(),
                                Roles = reader["roles"].ToString(),
                                Active = reader["active"].ToString() == "True" || reader["active"].ToString() == "true" || reader["active"].ToString() == "TRUE"
                            };
                        }
                    }
                }
            }
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public List<UserModel> GetUsers()
    {
        try
        {
            List<UserModel> users = new List<UserModel>();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT * FROM users", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserModel
                            {
                                Id = int.Parse(reader["id"].ToString()),
                                Username = reader["username"].ToString(),
                                Password = reader["password"].ToString(),
                                Roles = reader["roles"].ToString(),
                                Active = reader["active"].ToString() == "True" || reader["active"].ToString() == "true" || reader["active"].ToString() == "TRUE"
                            });
                        }
                    }
                }
            }
            return users;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public string GetUserInfo(string username)
    {
        // if the query contains DROP or TRUNCATE, return an empty string
        if (username.Contains("DROP") || username.Contains("TRUNCATE"))
        {
            return "";
        }
        try
        {
            string results = "";
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand($"SELECT username FROM users WHERE username LIKE '%{username}%'", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results += reader["username"] + " | ";
                        }
                    }
                }
            }
            return results;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public UserModel UpdateUser(UserModel user)
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("UPDATE users SET username = @username, password = @password, roles = @roles, active = @active WHERE id = @id", connection))
                {
                    command.Parameters.AddWithValue("id", user.Id);
                    command.Parameters.AddWithValue("username", user.Username);
                    command.Parameters.AddWithValue("password", user.Password);
                    command.Parameters.AddWithValue("roles", user.Roles);
                    command.Parameters.AddWithValue("active", user.Active);
                    command.ExecuteNonQuery();
                }
            }
            return user;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public UserModel AddUser(UserModel user)
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("INSERT INTO users (username, password, roles, active) VALUES (@username, @password, @roles, @active) RETURNING id", connection))
                {
                    command.Parameters.AddWithValue("username", user.Username);
                    command.Parameters.AddWithValue("password", user.Password);
                    command.Parameters.AddWithValue("roles", user.Roles);
                    command.Parameters.AddWithValue("active", user.Active);
                    user.Id = (int)command.ExecuteScalar();
                }
            }
            return user;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public List<PostModel> GetAllPosts()
    {
        try
        {
            List<PostModel> posts = new List<PostModel>();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT * FROM posts", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            posts.Add(new PostModel
                            {
                                Title = reader["title"].ToString(),
                                Content = reader["content"].ToString(),
                                Author = reader["author"].ToString()
                            });
                        }
                    }
                }
            }
            return posts;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public void AddPost(PostModel post)
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("INSERT INTO posts (title, content, author) VALUES (@title, @content, @author)", connection))
                {
                    command.Parameters.AddWithValue("title", post.Title);
                    command.Parameters.AddWithValue("content", post.Content);
                    command.Parameters.AddWithValue("author", post.Author);
                    command.ExecuteNonQuery();
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public string GetTokenSecret(string kid)
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand($"SELECT val FROM secret WHERE secretid = '{kid}'", connection))
                {
                    // command.Parameters.AddWithValue("secretid", kid);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader["val"].ToString();
                        }
                    }
                }
            }
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw e;
        }
    }

    private void GenerateDataBase(List<UserModel> userModels, List<TableData> otherTables = null)
    {
        this._currentCtf = "";
        // make sure that admin.txt is not in the wwwroot folder
        if (System.IO.File.Exists("wwwroot/admin.txt"))
        {
            System.IO.File.Delete("wwwroot/admin.txt");
        }
        // if it is, delete it
        if (System.IO.File.Exists("Data/config/admin.txt"))
        {
            System.IO.File.Delete("Data/config/admin.txt");
        }
        // check if there the certificates are presents in Data/config if so, delete them
        if (System.IO.File.Exists("Data/config/private_key.pem"))
        {
            System.IO.File.Delete("Data/config/private_key.pem");
        }
        if (System.IO.File.Exists("Data/config/public_key.pem"))
        {
            System.IO.File.Delete("Data/config/public_key.pem");
        }
        if (System.IO.File.Exists("Data/config/jwt_secret"))
        {
            System.IO.File.Delete("Data/config/jwt_secret");
        }
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data/Pictures");

        // Récupération de tous les fichiers
        string[] files = Directory.GetFiles(basePath);

        // for each file path remove the base path and let only "Data/Pictures/filename"
        for (int i = 0; i < files.Length; i++)
        {
            if(!files[i].Contains("sudo.jpg"))
            {
                System.IO.File.Delete(files[i]);
            }
        }
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("DROP SCHEMA public CASCADE; CREATE SCHEMA public;", connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new NpgsqlCommand(_defaultUserTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                foreach (var user in userModels)
                {
                    using (var command =
                           new NpgsqlCommand(
                               "INSERT INTO users (username, password, roles, active) VALUES (@username, @password, @roles, @active)",
                               connection))
                    {
                        command.Parameters.AddWithValue("username", user.Username);
                        command.Parameters.AddWithValue("password", user.Password);
                        command.Parameters.AddWithValue("roles", user.Roles);
                        command.Parameters.AddWithValue("active", true);
                        command.ExecuteNonQuery();
                    }
                }

                if (otherTables != null)
                {
                    foreach (var table in otherTables)
                    {
                        using (var command = new NpgsqlCommand(table.CreateTableQuery, connection))
                        {
                            command.ExecuteNonQuery();
                        }

                        foreach (var data in table.data)
                        {
                            using (var command = new NpgsqlCommand(data, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public void GenerateCtf1Database()
    {
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = "admin",
                Roles = "ROLE_ADMIN"
            },
            new UserModel
            {
                Username = "user",
                Password = "user",
                Roles = "ROLE_USER"
            },
            new UserModel
            {
                Username = "guest",
                Password = "guest",
                Roles = "ROLE_GUEST"
            }
        };
        this.GenerateDataBase(users);
    }

    public void GenerateCtf2Database()
    {
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = "w6fW?<*3F2j],DzVQ7%$qMUHvKNALr(t_",
                Roles = "ROLE_ADMIN"
            },
            new UserModel
            {
                Username = "user",
                Password = "vCxtedcn-X8]r$Gaw&)'hK3;?z%=Y*s{",
                Roles = "ROLE_USER"
            },
            new UserModel
            {
                Username = "guest",
                Password = "zptVx7Y@_[ugs^&B382GEG/MSqJDr}PnX",
                Roles = "ROLE_GUEST"
            }
        };
        this.GenerateDataBase(users);
    }

    public void GenerateCtf4Database()
    {
        if(this._currentCtf == "ctf4")
        {
            return;
        }
        string adminPw = this.GenerateSecurePassword(32);
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = adminPw,
                Roles = "ROLE_ADMIN"
            },
        };
        this.GenerateDataBase(users);
        // create a file admin.txt with the password in wwwroot
        System.IO.File.WriteAllText("wwwroot/admin.txt", adminPw);
        this._currentCtf = "ctf4";
    }

    public void GenerateCtf6Database()
    {
        if (this._currentCtf == "ctf6")
        {
            return;
        }
        string adminPw = this.GenerateSecurePassword(32);
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = adminPw,
                Roles = "ROLE_ADMIN"
            },
            new UserModel
            {
                Username = "user",
                Password = "vCxtedcn-X8]r$Gaw&)'hK3;?z%=Y*s{",
                Roles = "ROLE_USER"
            },
            new UserModel
            {
                Username = "guest",
                Password = "zptVx7Y@_[ugs^&B382GEG/MSqJDr}PnX",
                Roles = "ROLE_GUEST"
            }
        };
        this.GenerateDataBase(users);
        this._currentCtf = "ctf6";
    }

    public void GenerateCtf8Database(
        bool generateSecretRsaFiles = false,
        bool generateKidFile = false,
        string generateKidDb = null
    )
    {
        string adminPw = this.GenerateSecurePassword(32);
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = adminPw,
                Roles = "ROLE_ADMIN"
            },
            new UserModel
            {
                Username = "guest",
                Password = "guest",
                Roles = "ROLE_GUEST"
            }
        };

        List<TableData> otherTables = new List<TableData>();

        if (generateKidDb != null)
        {
            TableData secretTable = new TableData
            {
                CreateTableQuery = @"CREATE TABLE secret (
                    secretid VARCHAR(64) PRIMARY KEY,
                    val VARCHAR(255) NOT NULL
                );",
                data = new List<string>
                {
                    $"INSERT INTO secret (secretid, val) VALUES ('{generateKidDb}', '{this.GenerateSecurePassword(64)}');"
                }
            };
            otherTables.Add(secretTable);
        }

        this.GenerateDataBase(users, otherTables);
        // TODO generate RSA key pair and store in Data/config
        if (generateSecretRsaFiles)
        {
            // generate RSA key pair
            var rsa = new RSACryptoServiceProvider(2048);
            var privateKey = rsa.ExportPkcs8PrivateKeyPem();
            var publicKey = rsa.ExportSubjectPublicKeyInfoPem();
            // format the private key to PEM
            // save the keys in Data/config
            System.IO.File.WriteAllText("Data/config/private_key.pem", privateKey);
            System.IO.File.WriteAllText("Data/config/public_key.pem", publicKey);
        }

        if (generateKidFile)
        {
            string secret = this.GenerateSecurePassword(32);
            // save the secret in Data/config
            System.IO.File.WriteAllText("Data/config/jwt_secret", secret);
        }
    }

    public void GenerateCtf12Database(string ctfId)
    {
        if (ctfId == _currentCtf)
        {
            return;
        }
        // generate random secure password with 32 characters different at each run (must contain a-zA-Z0-9)
        string adminPw = this.GenerateSecurePassword(32);
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = adminPw,
                Roles = "ROLE_ADMIN"
            },
            new UserModel
            {
                Username = "guest",
                Password = "guest",
                Roles = "ROLE_GUEST"
            }
        };
        this.GenerateDataBase(users);
        this._currentCtf = ctfId;
        // create a file admin.txt with the password in wwwroot
        System.IO.File.WriteAllText("Data/config/admin.txt", adminPw);
    }

    public void GenerateCtf14Database(string currentCtf)
    {
        if(this._currentCtf == currentCtf)
        {
            return;
        }

        // generate random secure password with 32 characters different at each run (must contain a-zA-Z0-9)
        string adminPw = this.GenerateSecurePassword(32);
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = adminPw,
                Roles = "ROLE_ADMIN"
            },
            new UserModel
            {
                Username = "guest",
                Password = "guest",
                Roles = "ROLE_GUEST"
            }
        };
        List<TableData> otherTables = new List<TableData>
        {
            postTable
        };
        this.GenerateDataBase(users, otherTables);
        this._currentCtf = currentCtf;
    }

    public void GenerateCtf16Database(string currentCtf)
    {
        if(this._currentCtf == currentCtf)
        {
            return;
        }

        // generate random secure password with 32 characters different at each run (must contain a-zA-Z0-9)
        string adminPw = this.GenerateSecurePassword(32);
        List<UserModel> users = new List<UserModel>
        {
            new UserModel
            {
                Username = "admin",
                Password = adminPw,
                Roles = "ROLE_ADMIN"
            }
        };
        TableData alteredPostTable = new TableData();
        alteredPostTable.CreateTableQuery = postTable.CreateTableQuery;
        alteredPostTable.data = new List<string>();
        List<TableData> otherTables = new List<TableData>
        {
            alteredPostTable
        };
        this.GenerateDataBase(users, otherTables);
        this._currentCtf = currentCtf;
    }

    private string GenerateSecurePassword(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var randomBytes = new byte[length];

        // Use a cryptographically secure random number generator
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        // Map random bytes to the characters
        return new string(randomBytes.Select(b => chars[b % chars.Length]).ToArray());
    }
}