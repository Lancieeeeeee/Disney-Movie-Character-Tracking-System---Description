using System;
using System.Collections.Generic;
using System.Threading;

namespace DisneyCharacterTracker
{
    class Program
    {
        // Dictionaries to store character information
        static Dictionary<string, string> moviesDict = new Dictionary<string, string>();
        static Dictionary<string, string> rolesDict = new Dictionary<string, string>();
        static Dictionary<string, string> quotesDict = new Dictionary<string, string>();

        // Valid role options
        static readonly string[] validRoles = { "Protagonist", "Antagonist", "Sidekick", "Supporting" };

        static void Main(string[] args)
        {
            InitializeSampleData();

            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllCharacters();
                        break;
                    case "2":
                        AddCharacter();
                        break;
                    case "3":
                        EditCharacter();
                        break;
                    case "4":
                        RemoveCharacter();
                        break;
                    case "5":
                        SearchCharacter();
                        break;
                    case "6":
                        exit = ExitSystem();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter a number between 1 and 6.");
                        PauseAndContinue();
                        break;
                }
            }
        }

        // Initialize with some sample Disney characters
        static void InitializeSampleData()
        {
            moviesDict.Add("Mickey Mouse", "Steamboat Willie");
            rolesDict.Add("Mickey Mouse", "Protagonist");
            quotesDict.Add("Mickey Mouse", "Oh, boy!");

            moviesDict.Add("Elsa", "Frozen");
            rolesDict.Add("Elsa", "Protagonist");
            quotesDict.Add("Elsa", "Let it go!");

            moviesDict.Add("Scar", "The Lion King");
            rolesDict.Add("Scar", "Antagonist");
            quotesDict.Add("Scar", "Long live the king.");

        }

        // Display the main menu
        static void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("Disney Movie Character Tracking System");
            Console.WriteLine("=====================================");
            Console.WriteLine("1. Display all characters");
            Console.WriteLine("2. Add a new character");
            Console.WriteLine("3. Edit a character");
            Console.WriteLine("4. Remove a character");
            Console.WriteLine("5. Search for a character");
            Console.WriteLine("6. Exit");
            Console.WriteLine("-------------------------------------");
            Console.Write("Enter your choice (1-6): ");
        }

        // Display all characters in a formatted table
        static void DisplayAllCharacters()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("All Disney Characters");
            Console.WriteLine("=====================================");

            if (moviesDict.Count == 0)
            {
                Console.WriteLine("No characters found in the system.");
                PauseAndContinue();
                return;
            }

            // Table header
            Console.WriteLine("{0,-20} {1,-25} {2,-15} {3,-30}",
                "Character Name", "Movie Title", "Role", "Signature Quote");
            Console.WriteLine(new string('-', 90));

            // Display each character
            foreach (var character in moviesDict.Keys)
            {
                string movie = moviesDict[character];
                string role = rolesDict[character];
                string quote = quotesDict[character];

                Console.WriteLine("{0,-20} {1,-25} {2,-15} {3,-30}",
                    character, movie, role, quote);
            }

            PauseAndContinue();
        }

        // Add a new character to the system
        static void AddCharacter()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("Add a New Character");
            Console.WriteLine("=====================================");

            Console.Write("Enter character name: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Error: Character name cannot be empty.");
                PauseAndContinue();
                return;
            }

            if (moviesDict.ContainsKey(name))
            {
                Console.WriteLine($"Error: Character '{name}' already exists in the system.");
                PauseAndContinue();
                return;
            }

            Console.Write("Enter movie title: ");
            string movie = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(movie))
            {
                Console.WriteLine("Error: Movie title cannot be empty.");
                PauseAndContinue();
                return;
            }

            Console.Write("Enter role (Protagonist, Antagonist, Sidekick, Supporting): ");
            string role = Console.ReadLine().Trim();

            if (!IsValidRole(role))
            {
                Console.WriteLine("Error: Invalid role. Please enter one of: Protagonist, Antagonist, Sidekick, Supporting.");
                PauseAndContinue();
                return;
            }

            Console.Write("Enter signature quote: ");
            string quote = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(quote))
            {
                Console.WriteLine("Error: Signature quote cannot be empty.");
                PauseAndContinue();
                return;
            }

            // Add to all dictionaries to keep them synchronized
            moviesDict.Add(name, movie);
            rolesDict.Add(name, role);
            quotesDict.Add(name, quote);

            Console.WriteLine($"Success: Character '{name}' has been added to the system.");
            PauseAndContinue();
        }

        // Edit an existing character
        static void EditCharacter()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("Edit a Character");
            Console.WriteLine("=====================================");

            Console.Write("Enter character name to edit: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Error: Character name cannot be empty.");
                PauseAndContinue();
                return;
            }

            if (!moviesDict.ContainsKey(name))
            {
                Console.WriteLine($"Error: Character '{name}' not found in the system.");
                PauseAndContinue();
                return;
            }

            // Display current information
            Console.WriteLine($"\nCurrent information for '{name}':");
            Console.WriteLine($"Movie: {moviesDict[name]}");
            Console.WriteLine($"Role: {rolesDict[name]}");
            Console.WriteLine($"Quote: {quotesDict[name]}");

            Console.WriteLine("\nEnter new information (leave blank to keep current value):");

            Console.Write($"Movie [{moviesDict[name]}]: ");
            string movieInput = Console.ReadLine().Trim();
            string newMovie = string.IsNullOrEmpty(movieInput) ? moviesDict[name] : movieInput;

            Console.Write($"Role [{rolesDict[name]}]: ");
            string roleInput = Console.ReadLine().Trim();
            string newRole = string.IsNullOrEmpty(roleInput) ? rolesDict[name] : roleInput;

            if (!string.IsNullOrEmpty(roleInput) && !IsValidRole(newRole))
            {
                Console.WriteLine("Error: Invalid role. Edit cancelled.");
                PauseAndContinue();
                return;
            }

            Console.Write($"Quote [{quotesDict[name]}]: ");
            string quoteInput = Console.ReadLine().Trim();
            string newQuote = string.IsNullOrEmpty(quoteInput) ? quotesDict[name] : quoteInput;

            // Update all dictionaries to keep them synchronized
            moviesDict[name] = newMovie;
            rolesDict[name] = newRole;
            quotesDict[name] = newQuote;

            Console.WriteLine($"Success: Character '{name}' has been updated.");
            PauseAndContinue();
        }

        // Remove a character from the system
        static void RemoveCharacter()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("Remove a Character");
            Console.WriteLine("=====================================");

            Console.Write("Enter character name to remove: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Error: Character name cannot be empty.");
                PauseAndContinue();
                return;
            }

            if (!moviesDict.ContainsKey(name))
            {
                Console.WriteLine($"Error: Character '{name}' not found in the system.");
                PauseAndContinue();
                return;
            }

            // Display character information
            Console.WriteLine($"\nCharacter to remove:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Movie: {moviesDict[name]}");
            Console.WriteLine($"Role: {rolesDict[name]}");
            Console.WriteLine($"Quote: {quotesDict[name]}");

            Console.Write("\nAre you sure you want to remove this character? (Y/N): ");
            string confirmation = Console.ReadLine().Trim().ToUpper();

            if (confirmation == "Y")
            {
                // Remove from all dictionaries to keep them synchronized
                moviesDict.Remove(name);
                rolesDict.Remove(name);
                quotesDict.Remove(name);

                Console.WriteLine($"Success: Character '{name}' has been removed from the system.");
            }
            else
            {
                Console.WriteLine("Operation cancelled. Character was not removed.");
            }

            PauseAndContinue();
        }

        // Search for a specific character
        static void SearchCharacter()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("Search for a Character");
            Console.WriteLine("=====================================");

            Console.Write("Enter character name to search: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Error: Character name cannot be empty.");
                PauseAndContinue();
                return;
            }

            if (!moviesDict.ContainsKey(name))
            {
                Console.WriteLine($"Character '{name}' not found in the system.");
                PauseAndContinue();
                return;
            }

            // Display character information
            Console.WriteLine("\nCharacter Information:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Movie: {moviesDict[name]}");
            Console.WriteLine($"Role: {rolesDict[name]}");
            Console.WriteLine($"Quote: {quotesDict[name]}");

            PauseAndContinue();
        }

        // Exit the system with confirmation
        static bool ExitSystem()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("Exit System");
            Console.WriteLine("=====================================");

            Console.Write("Are you sure you want to exit the system? (Y/N): ");
            string confirmation = Console.ReadLine().Trim().ToUpper();

            if (confirmation == "Y")
            {
                Console.WriteLine("Thank you for using the Disney Movie Character Tracking System. Goodbye!");
                Thread.Sleep(2000);
                return true;
            }
            else
            {
                Console.WriteLine("Exit cancelled. Returning to main menu.");
                Thread.Sleep(1500);
                return false;
            }
        }

        // Validate if a role is valid
        static bool IsValidRole(string role)
        {
            foreach (string validRole in validRoles)
            {
                if (validRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // Pause execution and wait for user to continue
        static void PauseAndContinue()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}