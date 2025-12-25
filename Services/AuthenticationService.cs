using FC26Companion.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace FC26Companion.Services
{
    public class AuthenticationService
    {
        private readonly string _accountsFilePath;

        public AuthenticationService(string accountsFilePath)
        {
            _accountsFilePath = accountsFilePath;
        }

        public User? Authenticate(string username, string password) // Return nullable User
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var accounts = LoadAccounts();
            if (accounts == null || accounts.Count == 0)
            {
                return null;
            }

            if (!accounts.TryGetValue(username, out var user)) // Use TryGetValue for safer access
            {
                return null;
            }
            
            // Compare plaintext password
            if (user.Password == password) // Changed from user.PasswordHash == passwordHash
            {
                return user; // Authentication successful
            }

            return null; // Authentication failed
        }

        private Dictionary<string, User>? LoadAccounts() // Return nullable Dictionary
        {
            if (!File.Exists(_accountsFilePath))
            {
                return new Dictionary<string, User>(); // Return empty dictionary if file doesn't exist
            }

            try
            {
                var json = File.ReadAllText(_accountsFilePath);
                var deserializedAccounts = JsonConvert.DeserializeObject<Dictionary<string, User>>(json);
                return deserializedAccounts;
            }
            catch (JsonException)
            {
                // Log the exception in a real app
                return new Dictionary<string, User>(); // Return empty dictionary on deserialization error
            }
            catch (IOException)
            {
                // Log the exception in a real app
                return new Dictionary<string, User>(); // Return empty dictionary on IO error
            }
        }
    }
}
