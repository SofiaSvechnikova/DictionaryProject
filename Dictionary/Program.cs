using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Dictionary
{
    class WordEntry
    {
        public string Word { get; set; } = "";
        public List<string> Translations { get; set; } = new List<string>();
    }

    class DictionaryService
    {
        private List<WordEntry> words;

        public DictionaryService(List<WordEntry> words)
        {
            this.words = words;
        }

        public WordEntry FindWord(string searchWord)
        {
            foreach (var word in words)
            {
                if (word.Word.ToLower() == searchWord.ToLower())
                {
                    return word;
                }
            }

            return null;
        }

        public void AddWord(WordEntry word)
        {
            if (FindWord(word.Word) != null)
            {
                Console.WriteLine("Такое слово уже существует.");
                return;
            }
            else 
            {
                words.Add(word);
            }

        }

        public void DeleteWord(string searchWord)
        {
            var foundWord = FindWord(searchWord);

            if (foundWord != null)
            {
                words.Remove(foundWord);
                Console.WriteLine("Слово удалено.");
            }
            else
            {
                Console.WriteLine("Слово не найдено.");
            }
        }

        public void ReplaceWord(string oldWord, string newWord)
        {
            var word = FindWord(oldWord);

            if (word != null)
            {
                word.Word = newWord;
                Console.WriteLine("Слово заменено.");
            }
            else
            {
                Console.WriteLine("Слово не найдено.");
            }
        }

        public void AddTranslation(string searchWord, string newTranslation)
        {
            var word = FindWord(searchWord);

            if (word != null)
            {
                word.Translations.Add(newTranslation);
                Console.WriteLine("Перевод добавлен.");
            }
        }

        public void DeleteTranslation(string searchWord, string searchTranslation)
        {
            var word = FindWord(searchWord);

            if (word == null)
            {
                Console.WriteLine("Слово не найдено.");
                return;
            }

            if (word.Translations.Count <= 1)
            {
                Console.WriteLine("Нельзя удалить последний перевод.");
                return;
            }

            bool deleted = word.Translations.Remove(searchTranslation);

            if (deleted)
            {
                Console.WriteLine("Перевод удалён.");
            }
            else
            {
                Console.WriteLine("Перевод не найден.");
            }
        }

        public void ReplaceTranslation(
            string searchWord,
            string oldTranslation,
            string newTranslation)
        {
            var word = FindWord(searchWord);

            if (word == null)
            {
                Console.WriteLine("Слово не найдено.");
                return;
            }

            int index = word.Translations.IndexOf(oldTranslation);

            if (index == -1)
            {
                Console.WriteLine("Перевод не найден.");
                return;
            }

            word.Translations[index] = newTranslation;

            Console.WriteLine("Перевод заменён.");
        }

        public List<WordEntry> GetAllWords()
        {
            return words;
        }
    }

    class FileService
    {
        private string filePath = "dictionary.txt";

        public void Save(List<WordEntry> words)
        {
            List<string> lines = new List<string>();

            foreach (var word in words)
            {
                string line =
                    word.Word + "-" +
                    string.Join(",", word.Translations);

                lines.Add(line);
            }

            File.WriteAllLines(filePath, lines);
        }

        public List<WordEntry> Load()
        {
            List<WordEntry> words = new List<WordEntry>();

            if (!File.Exists(filePath))
            {
                return words;
            }

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                var parts = line.Split('-');

                if (parts.Length < 2)
                {
                    continue;
                }
                WordEntry word = new WordEntry();
                word.Word = parts[0];
                word.Translations = parts[1].Split(',').ToList();
                words.Add(word);
            }
            return words;
        }

        public void ExportWord(WordEntry word)
        {
            string text =
                word.Word + " - " +
                string.Join(", ", word.Translations);

            File.WriteAllText(word.Word + ".txt", text);
        }
    }

    class ConsoleUI
    {
        public void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1 - Добавить слово");
            Console.WriteLine("2 - Найти слово");
            Console.WriteLine("3 - Удалить слово");
            Console.WriteLine("4 - Добавить перевод");
            Console.WriteLine("5 - Удалить перевод");
            Console.WriteLine("6 - Показать словарь");
            Console.WriteLine("7 - Заменить слово");
            Console.WriteLine("8 - Заменить перевод");
            Console.WriteLine("9 - Экспорт слова");
            Console.WriteLine("0 - Выход");
        }

        public void ShowDictionary(List<WordEntry> words)
        {
            foreach (var word in words)
            {
                Console.WriteLine(
                    $"{word.Word} - {string.Join(", ", word.Translations)}");
            }
        }

        public WordEntry CreateWord()
        {
            WordEntry word = new WordEntry();

            Console.Write("Введите слово: ");
            word.Word = Console.ReadLine() ?? "";

            Console.Write("Количество переводов: ");
            int count = int.Parse(Console.ReadLine() ?? "1");

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Введите перевод {i + 1}: ");

                word.Translations.Add(
                    Console.ReadLine() ?? "");
            }

            return word;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            FileService fileService = new FileService();
            var words = fileService.Load();
            DictionaryService dictionaryService = new DictionaryService(words);
            ConsoleUI ui = new ConsoleUI();
            Console.WriteLine("Словарь");
            while (true)
            {
                ui.ShowMenu();

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    WordEntry word = ui.CreateWord();

                    dictionaryService.AddWord(word);
                }

                else if (choice == "2")
                {
                    Console.Write("Слово: ");
                    string searchWord = Console.ReadLine();

                    WordEntry word = dictionaryService.FindWord(searchWord);

                    if (word != null)
                    {
                        Console.WriteLine($"{word.Word} - {string.Join(", ", word.Translations)}");
                    }
                    else
                    {
                        Console.WriteLine("Слово не найдено.");
                    }
                }

                else if (choice == "3")
                {
                    Console.Write("Введите слово: ");
                    string searchWord = Console.ReadLine();

                    dictionaryService.DeleteWord(searchWord);
                }

                else if (choice == "4")
                {
                    Console.Write("Введите слово: ");
                    string searchWord = Console.ReadLine();

                    Console.Write("Введите перевод: ");
                    string translation = Console.ReadLine();

                    dictionaryService.AddTranslation(searchWord, translation);
                }

                else if (choice == "5")
                {
                    Console.Write("Введите слово: ");
                    string searchWord = Console.ReadLine();

                    Console.Write("Введите перевод: ");
                    string translation = Console.ReadLine();

                    dictionaryService.DeleteTranslation(searchWord, translation);
                }

                else if (choice == "6")
                {
                    ui.ShowDictionary(dictionaryService.GetAllWords());
                }

                else if (choice == "7")
                {
                    Console.Write("Старое слово: ");
                    string oldWord = Console.ReadLine();

                    Console.Write("Новое слово: ");
                    string newWord = Console.ReadLine();

                    dictionaryService.ReplaceWord(oldWord, newWord);
                }

                else if (choice == "8")
                {
                    Console.Write("Слово: ");
                    string word = Console.ReadLine();

                    Console.Write("Старый перевод: ");
                    string oldTranslation = Console.ReadLine();

                    Console.Write("Новый перевод: ");
                    string newTranslation = Console.ReadLine();

                    dictionaryService.ReplaceTranslation(word, oldTranslation, newTranslation);
                }

                else if (choice == "9")
                {
                    Console.Write("Введите слово: ");
                    string searchWord = Console.ReadLine();
                    WordEntry word = dictionaryService.FindWord(searchWord);

                    if (word != null)
                    {
                        fileService.ExportWord(word);
                        Console.WriteLine("Слово экспортировано.");
                    }
                    else
                    {
                        Console.WriteLine("Слово не найдено.");
                    }
                }

                else if (choice == "0")
                {
                    fileService.Save(dictionaryService.GetAllWords());
                    Console.WriteLine("Словарь сохранён.");
                    break;
                }
            }
        }
    }
}
