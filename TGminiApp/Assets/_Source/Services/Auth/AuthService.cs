using Feaature.Gameplay.Data;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Services.Auth
{
    public class AuthService
    {
        private readonly FirebaseAuth _auth;
        private readonly DatabaseReference _dbReference;

        public AuthService()
        {
            _auth = FirebaseAuth.DefaultInstance;
            _dbReference = FirebaseDatabase.DefaultInstance.RootReference;
        }

        public async Task<FirebaseUser> RegisterWithEmailAsync(string email, string password)
        {
            try
            {
                var authResult = await _auth.CreateUserWithEmailAndPasswordAsync(email, password);

                if (authResult.User != null)
                {
                    await SaveUserToDatabase(authResult.User.UserId, email);
                }

                return authResult.User;
            }
            catch (FirebaseException ex)
            {
                throw new Exception(GetReadableError((AuthError)ex.ErrorCode));
            }
        }

        public async Task<FirebaseUser> LoginWithEmailAsync(string email, string password)
        {
            try
            {
                var authResult = await _auth.SignInWithEmailAndPasswordAsync(email, password);
                return authResult.User;
            }
            catch (FirebaseException ex)
            {
                throw new Exception(GetReadableError((AuthError)ex.ErrorCode));
            }
        }

        private async Task SaveUserToDatabase(string userId, string email)
        {
            string json = JsonUtility.ToJson(new UserData { email = email, registeredAt = DateTime.UtcNow.ToString() });
            await _dbReference.Child("users").Child(userId).SetRawJsonValueAsync(json);
        }

        private string GetReadableError(AuthError error)
        {
            return error switch
            {
                AuthError.EmailAlreadyInUse => "This email is already in use.",
                AuthError.WrongPassword => "Incorrect password.",
                AuthError.UserNotFound => "User not found.",
                AuthError.InvalidEmail => "Invalid email format.",
                AuthError.WeakPassword => "Password is too weak.",
                _ => $"Authentication error: {error}"
            };
        }
    }
}