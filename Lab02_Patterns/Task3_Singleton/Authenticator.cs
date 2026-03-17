using System;

namespace Lab02_Patterns.Task3_Singleton
{
    public sealed class Authenticator
    {
        private static Authenticator _instance;
        private static readonly object _lock = new object();
        private Authenticator()
        {
            Console.WriteLine("Лог системи: Створено єдиний екземпляр Authenticator.");
        }

        public static Authenticator Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new Authenticator();
                        }
                    }
                }
                return _instance;
            }
        }
        public void AuthenticateUser(string username)
        {
            Console.WriteLine($"Користувач '{username}' успішно автентифікований у системі.");
        }
    }
}