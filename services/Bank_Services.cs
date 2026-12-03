
using BankSystem.Accounts;


namespace BankSystem.Services;
public class BankServices{
    public bool RegisterAccount(BankAccount Account)
    {
        if (Account == null)
        {
                throw new ArgumentNullException(nameof(Account), "Account cannot be null.");
        }

        if (BankAccount.users.Any(u => u.Email == Account.Email))
        {
                Console.WriteLine("Email already exists. Please try again.");
                return false;
        }
        else
        {
                BankAccount.users.Add(Account);
                return true;
        }
    }

    public bool VerifyAccount(BankAccount Account)
        {
            if (Account == null)
            {
                throw new ArgumentNullException("Account cannot be null.");
            }

            if (BankAccount.users.Any(u => u.Email == Account.Email && u.Password == Account.Password))
            {
                Console.WriteLine("Account verified successfully!");
                return true;
            }
            else
            {
                return false;
            }
    }

    public BankAccount? GetUser(int user_ID)
        {
            foreach (BankAccount user in BankAccount.users)
            {
                if (user.Id == user_ID)
                {
                    return user;
                }
            }

            return null;
    }

    public List<BankAccount> GetUsers()
    {
        return BankAccount.users;
    }

    public string? EditUser(int userID)
    {
        BankAccount? user = BankAccount.users.FirstOrDefault(u => u.Id == userID);

        if (user == null)
        {
            return null;
        }

        Console.WriteLine("Enter new username: ");
        string? new_username = Console.ReadLine()?.Trim().ToLower();
        if (string.IsNullOrWhiteSpace(new_username)){
            return("Username cannot be empty.\nReturning...");
                
        }
        if (new_username.Length < 3)
        {
            return("User must be 3 characters minimum");
               
        }
        if (new_username.All(char.IsDigit)){
            return("User cant be only numbers");
        }
            
        Console.WriteLine("Enter new email: ");
        string? new_email = Console.ReadLine()?.Trim().ToLower();
        if (string.IsNullOrWhiteSpace(new_email))
        {
            return ("Email cannot be empty.\nReturning...");
        }
        else if (!new_email.Contains("@gmail.com") || new_email.Length <= 10)
        {
            return("Invalid Email! Must be an valid email [example@gmail.com]");
        }
        
        Console.WriteLine("Enter new password: ");
        string? new_password = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(new_password))
        {
            return("Password cannot be empty.");
        }
        else if (new_password.Length < 6)
        {
            return("Password must contain at least 6 characters");
        }
        user.Username = new_username;
        user.Email = new_email;
        user.Password = new_password;
        return "User updated successfully!";
    }

    public string? DeleteUser(int userID)
    {
            BankAccount? user = BankAccount.users.FirstOrDefault(u => u.Id == userID);

            if (user == null)
            {
                return null;
            }

            BankAccount.users.Remove(user);
            return "User deleted successfully!";
    }

}