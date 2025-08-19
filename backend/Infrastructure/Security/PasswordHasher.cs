using System.Security.Cryptography;
using Application.Abstractions;

namespace Infrastructure.Security;
// This class implements the IPasswordHasher interface for hashing and verifying passwords.
public class PasswordHasher : IPasswordHasher
{
    // Hashes the provided password and generates a salt.
    public (byte[] hash, byte[] salt) Hash(string password)
    {
        // Create a new instance of HMACSHA512 for hashing.
        using var hmac = new HMACSHA512();

        // The salt is the key used by HMACSHA512.
        var salt = hmac.Key;

        // Compute the hash of the password using the salt.
        var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

        // Return the hash and the salt as a tuple.
        return (hash, salt);
    }

    // Verifies if the provided password matches the stored hash and salt.
    public bool Verify(string password, byte[] hash, byte[] salt)
    {
        // Create a new instance of HMACSHA512 with the provided salt.
        using var hmac = new HMACSHA512(salt);

        // Compute the hash of the provided password.
        var computed = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

        // Compare the computed hash with the stored hash and return the result.
        return computed.SequenceEqual(hash);
    }
}
