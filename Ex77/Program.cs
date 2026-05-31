using System;

namespace StringExercises
{
    class Program
    {
        static void Main()
        {
            int choice;

            do
            {
                Console.Clear();
                Console.WriteLine("===== STRING EXERCISES =====");
                Console.WriteLine("1. Input and print string");
                Console.WriteLine("2. Find string length");
                Console.WriteLine("3. Separate characters");
                Console.WriteLine("4. Reverse characters");
                Console.WriteLine("5. Count words");
                Console.WriteLine("6. Compare two strings");
                Console.WriteLine("7. Count alphabets, digits, special characters");
                Console.WriteLine("8. Count vowels and consonants");
                Console.WriteLine("9. Check substring");
                Console.WriteLine("10. Find substring position");
                Console.WriteLine("11. Check alphabet and case");
                Console.WriteLine("12. Count substring occurrences");
                Console.WriteLine("13. Insert substring");
                Console.WriteLine("0. Exit");

                Console.Write("\nChoose: ");
                choice = Convert.ToInt32(Console.ReadLine());

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        InputAndPrint();
                        break;

                    case 2:
                        FindLength();
                        break;

                    case 3:
                        SeparateCharacters();
                        break;

                    case 4:
                        ReverseCharacters();
                        break;

                    case 5:
                        CountWords();
                        break;

                    case 6:
                        CompareStrings();
                        break;

                    case 7:
                        CountCharacters();
                        break;

                    case 8:
                        CountVowelsConsonants();
                        break;

                    case 9:
                        CheckSubstring();
                        break;

                    case 10:
                        FindSubstringPosition();
                        break;

                    case 11:
                        CheckCharacterCase();
                        break;

                    case 12:
                        CountSubstringOccurrences();
                        break;

                    case 13:
                        InsertSubstring();
                        break;

                    case 0:
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                if (choice != 0)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 0);
        }

        static void InputAndPrint()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            Console.WriteLine("String: " + str);
        }

        static void FindLength()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            int length = 0;
            foreach (char c in str)
                length++;

            Console.WriteLine("Length = " + length);
        }

        static void SeparateCharacters()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            foreach (char c in str)
                Console.Write(c + " ");
        }

        static void ReverseCharacters()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            for (int i = str.Length - 1; i >= 0; i--)
                Console.Write(str[i] + " ");
        }

        static void CountWords()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            string[] words = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Total words = " + words.Length);
        }

        static void CompareStrings()
        {
            Console.Write("Input first string: ");
            string s1 = Console.ReadLine();

            Console.Write("Input second string: ");
            string s2 = Console.ReadLine();

            bool equal = true;

            if (s1.Length != s2.Length)
                equal = false;
            else
            {
                for (int i = 0; i < s1.Length; i++)
                {
                    if (s1[i] != s2[i])
                    {
                        equal = false;
                        break;
                    }
                }
            }

            Console.WriteLine(equal ? "Strings are equal" : "Strings are different");
        }

        static void CountCharacters()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            int alpha = 0, digit = 0, special = 0;

            foreach (char c in str)
            {
                if (char.IsLetter(c))
                    alpha++;
                else if (char.IsDigit(c))
                    digit++;
                else
                    special++;
            }

            Console.WriteLine("Alphabets = " + alpha);
            Console.WriteLine("Digits = " + digit);
            Console.WriteLine("Special Characters = " + special);
        }

        static void CountVowelsConsonants()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine().ToLower();

            int vowels = 0, consonants = 0;

            foreach (char c in str)
            {
                if (char.IsLetter(c))
                {
                    if ("aeiou".Contains(c))
                        vowels++;
                    else
                        consonants++;
                }
            }

            Console.WriteLine("Vowels = " + vowels);
            Console.WriteLine("Consonants = " + consonants);
        }

        static void CheckSubstring()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            Console.Write("Input substring: ");
            string sub = Console.ReadLine();

            if (str.Contains(sub))
                Console.WriteLine("Substring exists");
            else
                Console.WriteLine("Substring not found");
        }

        static void FindSubstringPosition()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            Console.Write("Input substring: ");
            string sub = Console.ReadLine();

            int pos = str.IndexOf(sub);

            if (pos >= 0)
                Console.WriteLine("Position = " + pos);
            else
                Console.WriteLine("Not found");
        }

        static void CheckCharacterCase()
        {
            Console.Write("Input character: ");
            char ch = Convert.ToChar(Console.ReadLine());

            if (char.IsLetter(ch))
            {
                if (char.IsUpper(ch))
                    Console.WriteLine("Uppercase");
                else
                    Console.WriteLine("Lowercase");
            }
            else
            {
                Console.WriteLine("Not an alphabet");
            }
        }

        static void CountSubstringOccurrences()
        {
            Console.Write("Input string: ");
            string str = Console.ReadLine();

            Console.Write("Input substring: ");
            string sub = Console.ReadLine();

            int count = 0;
            int index = 0;

            while ((index = str.IndexOf(sub, index)) != -1)
            {
                count++;
                index += sub.Length;
            }

            Console.WriteLine("Occurrences = " + count);
        }

        static void InsertSubstring()
        {
            Console.Write("Input original string: ");
            string str = Console.ReadLine();

            Console.Write("Input search string: ");
            string target = Console.ReadLine();

            Console.Write("Input string to insert: ");
            string insert = Console.ReadLine();

            int pos = str.IndexOf(target);

            if (pos != -1)
            {
                string result = str.Insert(pos, insert + " ");
                Console.WriteLine("Result: " + result);
            }
            else
            {
                Console.WriteLine("Search string not found");
            }
        }
    }
}