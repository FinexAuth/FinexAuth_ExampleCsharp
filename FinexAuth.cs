using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FinexAuth
{
    public class response_class
    {
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;
    }

    public class app_data_class
    {
        public string downloadLink { get; set; } = string.Empty;
    }

    public class Data
    {
        public string subscription { get; set; } = string.Empty;
        public string expiry { get; set; } = string.Empty;
        public string key { get; set; } = "N/A";
        public string expiration { get; set; } = "N/A";
    }

    public class user_data_class
    {
        public string username { get; set; } = string.Empty;
        public List<Data> subscriptions { get; set; } = new List<Data>();
        public string ip { get; set; } = "127.0.0.1";
        public string hwid { get; set; } = "HWID";
        public string createdate { get; set; } = "0";
        public string lastlogin { get; set; } = "0";
        public string CreationDate { get; set; } = "0";
        public string LastLoginDate { get; set; } = "0";
    }

    public class msg
    {
        public string author { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
        public string timestamp { get; set; } = string.Empty;
    }

    public class user
    {
        public string credential { get; set; } = string.Empty;
    }

    public class users
    {
        public string credential { get; set; } = string.Empty;
    }

    public class FinexAuth
    {
        private string BaseUrl = "https://finex-authenticator.pages.dev";

        public string name, ownerid, secret, version;

        public response_class response = new response_class();
        public app_data_class app_data = new app_data_class();
        public user_data_class user_data = new user_data_class();

        public bool initialized = false;
        public string saved_password = "";
        public string saved_license = "";

        private static string PinnedCertSha256 = "";

        public void pin_certificate(string sha256)
        {
            PinnedCertSha256 = sha256;
        }

        private static readonly HttpClient Http = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
        });
        
        // RSA public key modulus bytes matching C++ auth.hpp
        private static readonly byte[] Modulus = new byte[]
        {
            0xCC, 0x8D, 0x19, 0x42, 0x19, 0xF6, 0xC2, 0x26, 0x7C, 0x73, 0x1B, 0xEB, 0x3C, 0x4F, 0xE9, 0x4A,
            0x18, 0x76, 0x15, 0xFA, 0x3A, 0x8B, 0x22, 0xC3, 0xBE, 0x69, 0xC8, 0x0E, 0x3B, 0xEA, 0x72, 0x1D,
            0x7C, 0x2F, 0x17, 0x31, 0x96, 0x80, 0x0E, 0x99, 0x43, 0xFC, 0xFA, 0x18, 0xB0, 0x1A, 0x52, 0x40,
            0xC8, 0x7F, 0x1C, 0x68, 0xB8, 0x53, 0x2C, 0x1A, 0x98, 0x8C, 0xF7, 0xD7, 0xD2, 0x86, 0xD1, 0x95,
            0xC0, 0x38, 0xE9, 0x96, 0x3C, 0x87, 0xFF, 0x85, 0x45, 0x7F, 0xE0, 0xFF, 0xBC, 0x5B, 0xBB, 0x17,
            0x29, 0xE2, 0xD8, 0xBB, 0x98, 0x71, 0x7B, 0xD2, 0x97, 0x5C, 0xB5, 0x02, 0xAC, 0xC5, 0xA5, 0xA8,
            0x86, 0x41, 0xCD, 0x73, 0xC5, 0x7A, 0x63, 0x05, 0x4A, 0x9F, 0x13, 0xEC, 0xA2, 0x19, 0x17, 0x46,
            0xDD, 0x0B, 0xAD, 0x7A, 0xA4, 0x4A, 0x1A, 0x3B, 0xAC, 0x62, 0x4C, 0xB0, 0xB6, 0x4F, 0x91, 0x4D,
            0x69, 0xDC, 0xD4, 0xE4, 0x19, 0x7E, 0xFC, 0x7D, 0x6E, 0xCE, 0x67, 0xF2, 0xC9, 0x1F, 0x7E, 0xBC,
            0x4A, 0x1D, 0x8F, 0x66, 0x55, 0xDA, 0x27, 0x19, 0x28, 0xE9, 0x5F, 0xDB, 0xD5, 0x05, 0x3E, 0x22,
            0x7F, 0xF0, 0xA4, 0xE9, 0xA2, 0xB8, 0xD1, 0xB4, 0xAB, 0xE9, 0x44, 0x00, 0x49, 0xD4, 0x14, 0xD5,
            0x28, 0x2D, 0xF5, 0x75, 0xE6, 0xC3, 0xAD, 0x5D, 0xBC, 0x4E, 0x47, 0x20, 0x44, 0x2A, 0xE4, 0xF8,
            0x23, 0x6F, 0xF2, 0xDA, 0x29, 0xC4, 0xAA, 0x3C, 0x29, 0xAA, 0x76, 0x95, 0x68, 0x77, 0xC3, 0x1F,
            0x89, 0x2B, 0x34, 0x78, 0xA8, 0xAC, 0x9A, 0x6C, 0x9B, 0xA4, 0xF7, 0xCF, 0x1C, 0xFF, 0xF7, 0x4B,
            0x93, 0x8D, 0x2B, 0x90, 0x19, 0x50, 0x81, 0x73, 0xF5, 0xBF, 0xA9, 0x30, 0xAD, 0x8D, 0xE4, 0x45,
            0x33, 0xBA, 0x08, 0x2C, 0xFF, 0xA5, 0xAB, 0x6F, 0x62, 0x84, 0xCB, 0xF8, 0x4C, 0x77, 0x97, 0x23
        };

        public FinexAuth(string name, string ownerid, string version, string url = "https://checks-site.shagorshikdar733.workers.dev")
        {
            this.name = name;
            this.ownerid = ownerid;
            this.secret = ownerid;
            this.version = version;
            if (!string.IsNullOrEmpty(url))
            {
                this.BaseUrl = url.TrimEnd('/');
            }
        }

        public void CheckInit()
        {
            if (!initialized)
            {
                error("You must run the function KeyAuthApp.init(); first");
            }
        }

        public static void error(string message)
        {
            string folder = @"Logs", file = Path.Combine(folder, "ErrorLogs.txt");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            if (!File.Exists(file))
            {
                using (FileStream stream = File.Create(file))
                {
                    File.AppendAllText(file, DateTime.Now + " > This is the start of your error logs file");
                }
            }

            File.AppendAllText(file, DateTime.Now + $" > {message}" + Environment.NewLine);

            System.Windows.Forms.MessageBox.Show(message, "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            Environment.Exit(1);
        }

        private static string Sha256HexUpper(string value)
        {
            using var sha = SHA256.Create();
            byte[] digest = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
            return Convert.ToHexString(digest);
        }

        private static string Field(JsonElement resp, string key) =>
            resp.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "NONE";

        private static string BuildSignedPayload(string endpoint, JsonElement resp)
        {
            string variablesBlock = "";
            if (resp.TryGetProperty("variables", out var vars) && vars.ValueKind == JsonValueKind.Object)
            {
                var lines = vars.EnumerateObject()
                    .OrderBy(p => p.Name, StringComparer.Ordinal)
                    .Select(p => $"{p.Name}={(p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() : "")}")
                    .ToList();
                string joined = string.Join("\n", lines);
                if (joined.Length > 0) variablesBlock = joined + "\n";
            }

            bool success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;

            var parts = new[]
            {
                $"endpoint={Sha256HexUpper(endpoint)}",
                $"requestNonce={Sha256HexUpper(Field(resp, "requestNonce"))}",
                $"serverTimestamp={Sha256HexUpper(Field(resp, "serverTimestamp"))}",
                $"success={(success ? "1" : "0")}",
                $"message={Sha256HexUpper(Field(resp, "message"))}",
                $"username={Sha256HexUpper(Field(resp, "username"))}",
                $"subscription={Sha256HexUpper(Field(resp, "subscription"))}",
                $"expiry={Sha256HexUpper(Field(resp, "expiry"))}",
                $"serverVersion={Sha256HexUpper(Field(resp, "serverVersion"))}",
                $"value={Sha256HexUpper(Field(resp, "value"))}",
                $"variables={Sha256HexUpper(variablesBlock)}",
            };
            return string.Join("\n", parts) + "\n";
        }

        private static bool VerifySignature(string payload, string signatureB64)
        {
            try
            {
                using var rsa = RSA.Create();
                rsa.ImportParameters(new RSAParameters
                {
                    Modulus = Modulus,
                    Exponent = new byte[] { 1, 0, 1 } // exponent 65537 (0x01, 0x00, 0x01)
                });
                return rsa.VerifyData(Encoding.UTF8.GetBytes(payload), Convert.FromBase64String(signatureB64), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch { return false; }
        }

        private static string RandomNonce()
        {
            byte[] buf = RandomNumberGenerator.GetBytes(16);
            return Convert.ToHexString(buf).ToLowerInvariant();
        }

        private static string GetHwid()
        {
            try
            {
                return System.Security.Principal.WindowsIdentity.GetCurrent().User.Value;
            }
            catch
            {
                return "NONE";
            }
        }

        private async Task<JsonElement> Request(string endpoint, Dictionary<string, string> body)
        {
            string clientNonce = RandomNonce();
            body["clientNonce"] = clientNonce;
            body["clientTimestamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var res = await Http.PostAsync($"{BaseUrl}/{endpoint}", content);
            string raw = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(raw);
            var resp = doc.RootElement.Clone();

            // 1. Signature presence check
            string signature = Field(resp, "signature");
            if (signature == "NONE" || string.IsNullOrEmpty(signature))
                throw new Exception("Server response was not signed.");

            // 2. Cryptographic signature check
            if (!VerifySignature(BuildSignedPayload(endpoint, resp), signature))
                throw new Exception("Tamper detected. Access blocked.");

            // 3. Replay attack prevention: verify that the server response nonce matches the client nonce
            string serverNonce = Field(resp, "requestNonce");
            if (serverNonce != clientNonce)
                throw new Exception("Nonce mismatch detected.");

            return resp;
        }

        private void ParseResponse(JsonElement resp)
        {
            response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
            response.message = Field(resp, "message");

            if (response.success)
            {
                user_data.username = Field(resp, "username");
                string sub = Field(resp, "subscription");
                string exp = Field(resp, "expiry");
                user_data.hwid = GetHwid();
                user_data.ip = "127.0.0.1";
                user_data.CreationDate = UnixTimeToDateTime(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                user_data.LastLoginDate = UnixTimeToDateTime(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

                string expFormatted = exp;
                if (long.TryParse(exp, out long expUnix))
                {
                    expFormatted = UnixTimeToDateTime(expUnix);
                }

                if (sub != "NONE")
                {
                    user_data.subscriptions.Clear();
                    user_data.subscriptions.Add(new Data { subscription = sub, expiry = exp, expiration = expFormatted, key = "LicenseKey" });
                }
            }
        }

        public async Task init()
        {
            try
            {
                var resp = await Request("versioncheck", new Dictionary<string, string>
                {
                    ["secret"] = secret, ["appName"] = name, ["appVersion"] = version,
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
                if (response.success)
                {
                    initialized = true;
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task login(string username, string password, string tfa = "")
        {
            try
            {
                var resp = await Request("login", new Dictionary<string, string>
                {
                    ["username"] = username,
                    ["password"] = password,
                    ["hwid"] = GetHwid(),
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["appVersion"] = version,
                });
                ParseResponse(resp);
                if (response.success)
                {
                    saved_password = password;
                    saved_license = "";
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task register(string username, string password, string key, string email = "")
        {
            try
            {
                var resp = await Request("register", new Dictionary<string, string>
                {
                    ["username"] = username,
                    ["password"] = password,
                    ["licenseKey"] = key,
                    ["hwid"] = GetHwid(),
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["appVersion"] = version,
                });
                ParseResponse(resp);
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task license(string key, string tfa = "")
        {
            CheckInit();
            try
            {
                var resp = await Request("login", new Dictionary<string, string>
                {
                    ["licenseKey"] = key,
                    ["hwid"] = GetHwid(),
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["appVersion"] = version,
                });
                ParseResponse(resp);
                if (response.success)
                {
                    saved_password = "";
                    saved_license = key;
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task upgrade(string username, string key)
        {
            CheckInit();
            try
            {
                var resp = await Request("upgrade", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["username"] = username,
                    ["key"] = key
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task forgot(string username, string email)
        {
            CheckInit();
            try
            {
                var resp = await Request("forgot", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["username"] = username,
                    ["email"] = email
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public string expirydaysleft()
        {
            if (user_data.subscriptions.Count == 0) return "0";
            string expiry = user_data.subscriptions[0].expiry;
            if (expiry == "NONE" || expiry == "lifetime") return expiry;
            if (long.TryParse(expiry, out long exp))
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (exp <= now) return "0";
                return ((exp - now) / 86400).ToString();
            }
            return "0";
        }

        public static string UnixTimeToDateTime(long unixtime)
        {
            return DateTimeOffset.FromUnixTimeSeconds(unixtime).DateTime.ToString();
        }

        public async Task<List<users>> fetchOnline()
        {
            CheckInit();
            try
            {
                var resp = await Request("fetchonline", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name
                });
                if (resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True)
                {
                    if (resp.TryGetProperty("users", out var usersList) && usersList.ValueKind == JsonValueKind.Array)
                    {
                        return JsonSerializer.Deserialize<List<users>>(usersList.GetRawText());
                    }
                }
            }
            catch {}
            return new List<users>();
        }

        public async Task<List<msg>> chatget(string channel)
        {
            CheckInit();
            try
            {
                var resp = await Request("chatget", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["channel"] = channel
                });
                if (resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True)
                {
                    if (resp.TryGetProperty("messages", out var msgList) && msgList.ValueKind == JsonValueKind.Array)
                    {
                        return JsonSerializer.Deserialize<List<msg>>(msgList.GetRawText());
                    }
                }
            }
            catch {}
            return new List<msg>();
        }

        public async Task webhook(string id, string param)
        {
            CheckInit();
            try
            {
                var resp = await Request("webhook", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["webid"] = id,
                    ["params"] = param
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task setvar(string var, string data)
        {
            CheckInit();
            try
            {
                var resp = await Request("setvar", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["var"] = var,
                    ["data"] = data
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task getvar(string var)
        {
            CheckInit();
            try
            {
                var resp = await Request("getvar", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["var"] = var
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
                if (response.success)
                {
                    response.message = Field(resp, "response");
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task changeUsername(string newUsername)
        {
            CheckInit();
            try
            {
                var dict = new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["appVersion"] = version,
                    ["username"] = user_data.username,
                    ["newUsername"] = newUsername
                };

                if (!string.IsNullOrEmpty(saved_password))
                {
                    dict["password"] = saved_password;
                }
                else if (!string.IsNullOrEmpty(saved_license))
                {
                    dict["licenseKey"] = saved_license;
                }

                var resp = await Request("change_username", dict);
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
                if (response.success)
                {
                    user_data.username = newUsername;
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task log(string msg)
        {
            CheckInit();
            try
            {
                var resp = await Request("log", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["appVersion"] = version,
                    ["username"] = string.IsNullOrEmpty(user_data.username) ? "Guest" : user_data.username,
                    ["message"] = msg
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task check()
        {
            CheckInit();
            try
            {
                var resp = await Request("isapplicationpaused", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name
                });
                bool paused = Field(resp, "message") == "APPLICATION_PAUSED";
                response.success = !paused;
                response.message = paused ? "APPLICATION_PAUSED" : "Session active";
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task<string> var(string varName)
        {
            CheckInit();
            try
            {
                var resp = await Request("getvariable", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["appVersion"] = version,
                    ["varName"] = varName
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
                return Field(resp, "value");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
                return null;
            }
        }

        public async Task<bool> chatsend(string msg, string channel)
        {
            CheckInit();
            try
            {
                var resp = await Request("chatsend", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["message"] = msg,
                    ["channel"] = channel
                });
                return resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
            }
            catch { return false; }
        }

        public async Task logout()
        {
            CheckInit();
            user_data = new user_data_class();
            saved_password = "";
            saved_license = "";
            response.success = true;
            response.message = "Logged out successfully";
            await Task.CompletedTask;
        }

        public async Task<byte[]> download(string file)
        {
            CheckInit();
            try
            {
                var resp = await Request("download", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["fileid"] = file
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                if (response.success)
                {
                    string fileContents = Field(resp, "contents");
                    return Convert.FromBase64String(fileContents);
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
            return new byte[0];
        }

        public async Task enable2fa(string code)
        {
            CheckInit();
            try
            {
                var resp = await Request("enable2fa", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["code"] = code
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task disable2fa(string code)
        {
            CheckInit();
            try
            {
                var resp = await Request("disable2fa", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["code"] = code
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }

        public async Task ban(string reason)
        {
            CheckInit();
            try
            {
                var resp = await Request("ban", new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["appName"] = name,
                    ["reason"] = reason
                });
                response.success = resp.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
                response.message = Field(resp, "message");
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
        }
    }
}
