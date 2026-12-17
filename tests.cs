namespace Banksystem
{
    // Banksystem
    public class BankAccount
    {
        public string AccountHolder { get; private set; }
        public string AccountNumber { get; private set; }
        public decimal Balance { get; private set; }

        // Hovede konstruktionen for banksystemet
        public BankAccount(string holder, string number)
        {
            AccountHolder = holder;
            AccountNumber = number;
        }
        //INPUT VALIDERING
        private bool ValidateAmount(decimal amount) 
        {
            if (amount < 99)
            {
                Console.WriteLine("Beløbet skal være mindst 100.");
                return false;
            }
            return true;
        }
        // Indsæt et beløb
        public void Deposit(decimal amount)
        {
            if (!ValidateAmount(amount))
                return;
            
            Balance += amount;
            Console.WriteLine($"Indsat {amount:C}. Ny saldo: {Balance:C}");
        }

        // Hæv et beløb
        public void Withdraw(decimal amount)
        {
            if (!ValidateAmount(amount))
                return;
            
            if (amount > Balance)
            {
                Console.WriteLine("Ikke nok penge på kontoen.");
                return;
            }
            Balance -= amount;
            Console.WriteLine($"Hævet {amount:C}. Ny saldo: {Balance:C}");
        }

        // Viser kontooversigten
        public void ShowAccountInfo()
        {
            Console.WriteLine("=== Konto Information ===");
            Console.WriteLine($"Kontohaver: {AccountHolder}");
            Console.WriteLine($"Kontonummer: {AccountNumber}");
            Console.WriteLine($"Saldo: {Balance:C}");
        }
    }

    public class User
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public List<BankAccount> Accounts { get; private set; }
        public bool IsAdmin { get; private set; }

        public User(string username, string password, bool isAdmin = false)
        {
            Username = username;
            Password = password;
            IsAdmin = isAdmin;

            Accounts = new List<BankAccount>();
        }
        public void EditUsername(string newUsername)
        {
            Username = newUsername;
        }
    }
    class Program
    {
        static void Main()
        {

            Console.WriteLine("Velkommen til Homer simpsons bank fillial");
            
            // STEP 3 - Bruger array
            User[] users = new User[4];

            users[0] = new User("bruger1", "1234");
            users[1] = new User("bruger2", "7913");
            users[2] = new User("bruger3", "0000");
            users[3] = new User("admin", "123456", isAdmin: true);

            Console.Write("Indtast brugernavn: ");
            string username = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Indtast adgangskode: ");
            string password = Console.ReadLine()?.Trim() ?? "";

            User? loggedInUser = Array.Find(users, u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            // validering af login
            if (loggedInUser == null)
            {
                Console.WriteLine("Ugyldigt brugernavn eller adgangskode.");
                return;
            }
            
            if (loggedInUser.IsAdmin)
            {
                while (true)
                {
                    Console.WriteLine("\n=== Administratormenu ===");
                    Console.WriteLine("1. Opret bruger");
                    Console.WriteLine("2. Rediger bruger");
                    Console.WriteLine("3. Slet bruger");
                    Console.WriteLine("4. Vis brugere");
                    Console.WriteLine("5. Opret konto");
                    Console.WriteLine("6. Rediger konto");
                    Console.WriteLine("7. Slet konto");
                    Console.WriteLine("8. Vis konti");
                    Console.WriteLine("9. Afslut");
                    Console.Write("Vælg: ");

                    string adminChoice = Console.ReadLine() ?? "";

                    switch (adminChoice)
                    {
                        case "1": // Opret bruger
                            Console.Write("Indtast nyt brugernavn: ");
                            string newUsername = Console.ReadLine() ?? "";

                            Console.Write("Indtast ny adgangskode: ");
                            string newPassword = Console.ReadLine() ?? "";

                            Array.Resize(ref users, users.Length + 1); //spørgsmål til underviser?

                            users[users.Length - 1] = new User(newUsername, newPassword);
                            Console.WriteLine($"Brugeren {newUsername} er oprettet.");

                            break;

                        case "2": // Redigere bruger
                            Console.Write("Indtast brugernavn der skal redigeres: ");
                            string searchUsername = Console.ReadLine()?.Trim() ?? "";

                            User? foundUser = Array.Find(users, u => 
                                !string.IsNullOrEmpty(u.Username) &&
                                u.Username.Equals(searchUsername, StringComparison.OrdinalIgnoreCase)); //finder bruger fra Array
                            
                            if (foundUser == null)
                            {
                                Console.WriteLine("Bruger findes ikke.");
                                break;
                            }
                            
                            Console.Write("Indtast nyt brugernavn: ");
                            string editedUsername = Console.ReadLine()?.Trim() ?? "";

                            foundUser.EditUsername(editedUsername);

                            break;
                            
                        case "3": // Slet bruger
                            break;
                        case "4": // Vis bruger)
                            Console.WriteLine("Vis bruger aktiveret");
                            int userIndex = 0;
                            Console.WriteLine($"Antal brugere: {users.Length}");
                                while (userIndex < users.Length)
                            {
                                Console.WriteLine($"Brugernavn: {users[userIndex].Username}");
                                Console.WriteLine($"Admin: {users[userIndex].IsAdmin}");
                                Console.WriteLine($"Konto: {users[userIndex].Accounts.Count}");
                                    userIndex++;
                            }
                            break;

                        case "5": // opret Konti
                            break;
                        case "6": // Redigere Konti
                            break;
                        case "7": // Slet Konti
                            break;
                        case "8": // Vis Konti
                            break;
                        case "0": // Skift mellem bruger
                            break;
                        case "9":
                            Console.WriteLine("På gensyn. Farvel!");
                            return;

                        default:
                            Console.WriteLine("Ugyldigt valg.");
                            break;
                    }
                }

            }

            // Hent navnet fra den fundne bruger
            string name = loggedInUser.Username;

            // kontooprettelse
            Console.Write("Indtast kontonummer: ");
            string accountNumber = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(accountNumber))
            {
                Console.WriteLine("ugyldigt Kontonummer.");
                return;
            }
            //opretter liste til flere kontoere
            List<BankAccount> accounts = loggedInUser.Accounts;

            BankAccount account = new BankAccount(name, accountNumber);
            accounts.Add(account);

            // Her køre menuen med en while loop
            while (true)
            {
                Console.WriteLine("\nVælg en handling:");
                Console.WriteLine("1. Indsæt et beløb");
                Console.WriteLine("2. Hæv et beløb");
                Console.WriteLine("3. Vis kontooversigten");
                Console.WriteLine("4. Opret Konto");
                Console.WriteLine("5. Slet Konto");
                Console.WriteLine("6. overføre beløb");
                Console.WriteLine("7. Afslut");
                Console.Write("Vælg: ");

                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        Console.Write("Indtast beløb: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                            account.Deposit(depositAmount);
                        else
                            Console.WriteLine("Ugyldigt beløb.");
                        break;

                    case "2":
                        Console.Write("Indtast beløb: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                            account.Withdraw(withdrawAmount);
                        else
                            Console.WriteLine("Ugyldigt beløb.");
                        break;

                    case "3": // Vis kontooversigten
                        int i = 0;

                        while (i < accounts.Count)
                        {
                            accounts[i].ShowAccountInfo();
                            i++;
                        }

                        break;

                    case "4": // Opret en ny konto
                        Console.Write("Indtast Kontonummer: ");
                        string newAccountNumber = Console.ReadLine()?.Trim() ?? "";
                        BankAccount newAccount = new BankAccount(name, newAccountNumber);
                        accounts.Add(newAccount);
                        break;

                    case "5": // Slet en konto
                        Console.Write("Vælg kontonummer der skal slettes: ");
                        string deleteAccountNumber = Console.ReadLine()?.Trim() ?? "";

                       int j = 0;
                       while (j < accounts.Count)
                        {
                            if (accounts[j].AccountNumber == deleteAccountNumber)
                            {
                                if (accounts[j].Balance == 0)
                                {
                                    accounts.RemoveAt(j);
                                }
                                break;
                            }
                            j++;
                        }

                        break;
                    
                    case "6": // Overfør beløb mellem konti
                        BankAccount? fromAccount = null;
                        BankAccount? toAccount = null;
                        Console.Write("Overfør fra kontonummer: ");
                        string fromAccountNumber = Console.ReadLine()?.Trim() ?? "";
                        
                        Console.Write("Overfør til kontonummer: ");
                        string toAccountNumber = Console.ReadLine()?.Trim() ?? "";
                        
                        int k = 0;

                        while (k < accounts.Count)
                        {
                            if (accounts[k].AccountNumber == fromAccountNumber) // Find afsenderkontoen
                            {
                                fromAccount = accounts[k]; 
                            }
                            if (accounts[k].AccountNumber == toAccountNumber) // Find modtagerkontoen
                            {
                                toAccount = accounts[k];
                            }

                            k++;
                        }
                        if (fromAccount != null
                        && toAccount != null
                        && fromAccount != toAccount)
                        {
                            Console.Write("Indtast beløb der skal overføres: ");

                            if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount)
                            && transferAmount >= 100
                            && fromAccount.Balance >= transferAmount)
                            {
                                fromAccount.Withdraw(transferAmount);
                                toAccount.Deposit(transferAmount);
                                Console.WriteLine("Overførsel gennemført.");
                            }
                            else
                            {
                                Console.WriteLine("Ugyldigt beløb eller utilstrækkelig saldo.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("En eller begge kontonumre er ugyldige.");
                        }
                        
                        break;

                    case "7":
                        Console.WriteLine("På gensyn. Farvel!");
                        return;

                    default:
                        Console.WriteLine("Ugyldigt valg.");
                        break;
                }
            }
        }
    }
}