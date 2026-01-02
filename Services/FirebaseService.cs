using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;

namespace odev3gorsel.Services
{
    public class FirebaseService
    {
        private const string WebApiKey = "AIzaSyD0i80RGeYTPWRh2ZDwdAvcsZAJaDSccyE";
        private const string FirebaseUrl = "https://gorselpodev3-default-rtdb.firebaseio.com/";
        private const string AuthDomain = "gorselpodev3.firebaseapp.com";

        private readonly FirebaseAuthClient _authClient;
        public readonly FirebaseClient _dbClient;

        public FirebaseService()
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = WebApiKey,
                AuthDomain = AuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };

            _authClient = new FirebaseAuthClient(config);
            _dbClient = new FirebaseClient(FirebaseUrl);
        }

        public async Task<UserCredential> RegisterUser(string email, string password)
        {
            return await _authClient.CreateUserWithEmailAndPasswordAsync(email, password);
        }

        public async Task<UserCredential> LoginUser(string email, string password)
        {
            return await _authClient.SignInWithEmailAndPasswordAsync(email, password);
        }
    }
}