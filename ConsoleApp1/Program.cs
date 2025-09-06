using System;

public class SwapHelper
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
}

public class EmployeePasswordManager
{
    private Dictionary<string, string> employeeCredentials;

    public EmployeePasswordManager()
    {
        employeeCredentials = new Dictionary<string, string>();
    }

    public bool AddEmployee(string login, string password)
    {
        if (employeeCredentials.ContainsKey(login))
        {
            Console.WriteLine("Логін вже існує!");
            return false;
        }

        employeeCredentials.Add(login, password);
        Console.WriteLine($"Співробітник {login} успішно доданий.");
        return true;
    }

    public bool RemoveEmployee(string login)
    {
        if (employeeCredentials.Remove(login))
        {
            Console.WriteLine($"Співробітник {login} успішно видалений.");
            return true;
        }

        Console.WriteLine("Логін не знайдено!");
        return false;
    }

    public bool UpdateEmployee(string login, string newPassword)
    {
        if (employeeCredentials.ContainsKey(login))
        {
            employeeCredentials[login] = newPassword;
            Console.WriteLine($"Інформація для {login} успішно оновлена.");
            return true;
        }

        Console.WriteLine("Логін не знайдено!");
        return false;
    }

    public string GetPassword(string login)
    {
        if (employeeCredentials.TryGetValue(login, out string password))
        {
            return password;
        }

        return "Логін не знайдено!";
    }

    public void DisplayAllEmployees()
    {
        Console.WriteLine("\nСписок співробітників:");
        foreach (var employee in employeeCredentials)
        {
            Console.WriteLine($"Логін: {employee.Key}, Пароль: {employee.Value}");
        }
    }
}

public class EnglishUkrainianDictionary
{
    private Dictionary<string, List<string>> dictionary;

    public EnglishUkrainianDictionary()
    {
        dictionary = new Dictionary<string, List<string>>();
    }

    public bool AddWord(string englishWord, List<string> ukrainianTranslations)
    {
        if (dictionary.ContainsKey(englishWord.ToLower()))
        {
            Console.WriteLine("Слово вже існує в словнику!");
            return false;
        }

        dictionary.Add(englishWord.ToLower(), ukrainianTranslations);
        Console.WriteLine($"Слово '{englishWord}' успішно додано.");
        return true;
    }

    public bool RemoveWord(string englishWord)
    {
        if (dictionary.Remove(englishWord.ToLower()))
        {
            Console.WriteLine($"Слово '{englishWord}' успішно видалено.");
            return true;
        }

        Console.WriteLine("Слово не знайдено!");
        return false;
    }

    public bool RemoveTranslation(string englishWord, string ukrainianTranslation)
    {
        string key = englishWord.ToLower();

        if (dictionary.ContainsKey(key))
        {
            if (dictionary[key].Remove(ukrainianTranslation))
            {
                Console.WriteLine($"Переклад '{ukrainianTranslation}' успішно видалено.");
                return true;
            }
            else
            {
                Console.WriteLine("Переклад не знайдено!");
                return false;
            }
        }

        Console.WriteLine("Слово не знайдено!");
        return false;
    }

    public bool UpdateWord(string oldEnglishWord, string newEnglishWord)
    {
        string oldKey = oldEnglishWord.ToLower();
        string newKey = newEnglishWord.ToLower();

        if (dictionary.ContainsKey(oldKey) && !dictionary.ContainsKey(newKey))
        {
            var translations = dictionary[oldKey];
            dictionary.Remove(oldKey);
            dictionary.Add(newKey, translations);
            Console.WriteLine($"Слово '{oldEnglishWord}' змінено на '{newEnglishWord}'.");
            return true;
        }

        Console.WriteLine("Неможливо змінити слово!");
        return false;
    }

    public bool UpdateTranslation(string englishWord, string oldTranslation, string newTranslation)
    {
        string key = englishWord.ToLower();

        if (dictionary.ContainsKey(key))
        {
            int index = dictionary[key].IndexOf(oldTranslation);
            if (index != -1)
            {
                dictionary[key][index] = newTranslation;
                Console.WriteLine($"Переклад '{oldTranslation}' змінено на '{newTranslation}'.");
                return true;
            }
            else
            {
                Console.WriteLine("Переклад не знайдено!");
                return false;
            }
        }

        Console.WriteLine("Слово не знайдено!");
        return false;
    }

    public List<string> SearchTranslation(string englishWord)
    {
        string key = englishWord.ToLower();

        if (dictionary.TryGetValue(key, out List<string> translations))
        {
            return translations;
        }

        return new List<string> { "Слово не знайдено в словнику!" };
    }

    public void DisplayAllWords()
    {
        Console.WriteLine("\nАнгло-український словник:");
        foreach (var word in dictionary)
        {
            Console.WriteLine($"{word.Key}: {string.Join(", ", word.Value)}");
        }
    }
}


class Program
{
    static void Main()
    {
        int x = 5, y = 10;
        Console.WriteLine($"До обміну: x = {x}, y = {y}");
        SwapHelper.Swap(ref x, ref y);
        Console.WriteLine($"Після обміну: x = {x}, y = {y}");

        string str1 = "Hello", str2 = "World";
        Console.WriteLine($"До обміну: str1 = {str1}, str2 = {str2}");
        SwapHelper.Swap(ref str1, ref str2);
        Console.WriteLine($"Після обміну: str1 = {str1}, str2 = {str2}");

        EmployeePasswordManager manager = new EmployeePasswordManager();

        manager.AddEmployee("ivanov", "password123");
        manager.AddEmployee("petrov", "qwerty");
        manager.AddEmployee("sydorov", "secret");

        manager.DisplayAllEmployees();

        Console.WriteLine($"\nПароль для petrov: {manager.GetPassword("petrov")}");

        manager.UpdateEmployee("petrov", "newpassword456");

        manager.RemoveEmployee("sydorov");

        manager.DisplayAllEmployees();

        EnglishUkrainianDictionary dictionary = new EnglishUkrainianDictionary();

        dictionary.AddWord("apple", new List<string> { "яблуко", "яблунька" });
        dictionary.AddWord("book", new List<string> { "книга", "підручник", "брошура" });
        dictionary.AddWord("computer", new List<string> { "комп'ютер", "обчислювач" });

        dictionary.DisplayAllWords();

        Console.WriteLine($"\nПереклад слова 'book': {string.Join(", ", dictionary.SearchTranslation("book"))}");

        dictionary.UpdateTranslation("book", "брошура", "зошит");

        dictionary.RemoveTranslation("apple", "яблунька");

        dictionary.UpdateWord("computer", "pc");

        dictionary.RemoveWord("apple");

        dictionary.DisplayAllWords();

        Console.WriteLine($"\nПошук неіснуючого слова: {string.Join(", ", dictionary.SearchTranslation("unknown"))}");
    }
}