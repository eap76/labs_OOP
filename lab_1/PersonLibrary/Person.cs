using System.Globalization;
using System.Text.RegularExpressions;

namespace lab_1.PersonLibrary
{
	/// <summary>
	/// Класс, описывающий человека
	/// Хранит имя, фамилию, возраст, пол
	/// Выполняет проверку данных о человеке
	/// </summary>
	public class Person
	{
		/// <summary>
		/// Минимально допустимый возраст
		/// </summary>
		public const int MinAge = 0;

		/// <summary>
		/// Максимально допустимый возраст
		/// </summary>
		public const int MaxAge = 100;

		/// <summary>
		/// Проверка на кириллицу
		/// </summary>
		private const string RussianPattern =
			@"^[а-яА-ЯёЁ]+(?:[\s-][а-яА-ЯёЁ]+)*$";

		/// <summary>
		/// Проверка на латиницу
		/// </summary>
		private const string EnglishPattern =
			@"^[a-zA-Z]+(?:[\s-][a-zA-Z]+)*$";

		private string _firstName;
		private string _lastName;
		private int _age;
		private Gender _gender;

		/// <summary>
		/// Создание объекта для заполнения через свойства
		/// </summary>
		public Person()
		{
		}

		/// <summary>
		/// Создание случайных людей
		/// </summary>
		private static Random _randomGenerator = new Random();

		/// <summary>
		/// Создает нового человека с заданными характеристиками
		/// </summary>
		/// <param name="firstName">Имя человека</param>
		/// <param name="lastName">Фамилия человека</param>
		/// <param name="age">Возраст человека</param>
		/// <param name="gender">Пол человека</param>
		public Person(string firstName, string lastName, int age, Gender gender)
		{
			_firstName = firstName;
			_lastName = lastName;
			_age = age;
			_gender = gender;
		}

		/// <summary>
		/// Возвращает имя человека
		/// </summary>
		public string FirstName
		{
			get { return _firstName; }
			set
			{
				string formattedName = ValidateAndFormat(value, "Имя");
				CheckLanguage(formattedName, _lastName);
				_firstName = formattedName;
			}
		}

		/// <summary>
		/// Возвращает фамилию человека
		/// </summary>
		public string LastName
		{
			get { return _lastName; }
			set
			{
				string formattedSurname = ValidateAndFormat(value, "Фамилия");
				CheckLanguage(_firstName, formattedSurname);
				_lastName = formattedSurname;
			}
		}

		/// <summary>
		/// Возвращает возраст человека
		/// </summary>
		public int Age
		{
			get { return _age; }
			set
			{
				if (value < MinAge || value > MaxAge)
				{
					throw new ArgumentOutOfRangeException(nameof(value),
						$"Возраст должен быть в диапазоне от {MinAge} до {MaxAge}.");
				}
				_age = value;
			}
		}

		/// <summary>
		/// Возвращает пол человека
		/// </summary>
		public Gender Gender
		{
			get { return _gender; }
			set { _gender = value; }
		}

		/// <summary>
		/// Читает данные о человеке с клавиатуры и создает нового человека
		/// </summary>
		/// <returns>Новый объект</returns>
		public static Person ReadFromConsole()
		{
			Person person = new Person();

			// Ввод имени с проверкой
			while (true)
			{
				Console.Write("Введите имя: ");
				try
				{
					person.FirstName = Console.ReadLine();
					break;
				}
				catch (ArgumentException exception)
				{
					Console.WriteLine($"Ошибка: {exception.Message}");
				}
			}

			// Ввод фамилии с проверкой
			while (true)
			{
				Console.Write("Введите фамилию: ");
				try
				{
					person.LastName = Console.ReadLine();
					break;
				}
				catch (ArgumentException exception)
				{
					Console.WriteLine($"Ошибка: {exception.Message}");
				}
			}

			// Ввод возраста с проверкой
			while (true)
			{
				Console.Write($"Введите возраст (от {MinAge} до {MaxAge}): ");
				string input = Console.ReadLine();

				// Защита от ввода букв
				if (int.TryParse(input, out int age))
				{
					try
					{
						person.Age = age;
						break;
					}
					catch (ArgumentOutOfRangeException exception)
					{
						// Защита от отрицательного или слишком большого возраста
						Console.WriteLine($"Ошибка: {exception.Message}");
					}
				}
				else
				{
					Console.WriteLine("Ошибка: возраст должен быть числом.");
				}
			}

			// Ввод пола
			while (true)
			{
				Console.Write("Введите пол (М - мужской, Ж - женский): ");
				string input = Console.ReadLine()?.ToUpper();

				if (input == "М")
				{
					person.Gender = Gender.Male;
					break;
				}
				else if (input == "Ж")
				{
					person.Gender = Gender.Female;
					break;
				}
				else
				{
					Console.WriteLine("Ошибка: введите 'М' или 'Ж'.");
				}
			}

			return person;
		}

		/// <summary>
		/// Выводит данные о человеке на экран.
		/// </summary>
		public void PrintToConsole()
		{
			string genderStr = _gender == Gender.Male ? "Мужской" : "Женский";
			Console.WriteLine($"{_lastName} {_firstName}, " +
				$"Возраст: {_age}, Пол: {genderStr}");
		}

		/// <summary>
		/// Генерирует случайного человека
		/// </summary>
		/// <returns>Случайно сгенерированный объект</returns>
		public static Person GetRandomPerson()
		{
			string[] maleNames =
			{
				"Иван", "Александр", "Дмитрий", "Сергей", "Андрей",
				"Алексей", "Максим", "Михаил", "Николай", "Владимир"
			};

			string[] femaleNames =
			{
				"Мария", "Анна", "Екатерина", "Ольга", "Наталья",
				"Елена", "Татьяна", "Ирина", "Светлана", "Юлия"
			};

			string[] maleSurnames =
			{
				"Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов",
				"Попов", "Васильев", "Соколов", "Михайлов", "Новиков"
			};

			string[] femaleSurnames =
			{
				"Иванова", "Петрова", "Сидорова", "Смирнова", "Кузнецова",
				"Попова", "Васильева", "Соколова", "Михайлова", "Новикова"
			};

			// Случайно выбираем пол
			Gender randomGender = _randomGenerator.Next(2) == 0
				? Gender.Male
				: Gender.Female;

			// В зависимости от пола выбираем имя и фамилию
			string[] names = randomGender == Gender.Male 
				? maleNames 
				: femaleNames;
			string[] surnames = randomGender == Gender.Male 
				? maleSurnames 
				: femaleSurnames;

			// Выбираем случайное имя, фамилию и возраст
			string randomName = names[
				_randomGenerator.Next(names.Length)];
			
			string randomSurname = surnames[
				_randomGenerator.Next(surnames.Length)];
			
			int randomAge = _randomGenerator.Next(MinAge, MaxAge);

			return new Person(randomName, randomSurname, 
				randomAge, randomGender);
		}
		
		/// <summary>
		/// Проверяет строку на символы и регистр
		/// </summary>
		/// <param name="value">Проверяемая строка</param>
		/// <param name="fieldTitle">Название поля для сообщения</param>
		/// <returns>Измененная строка</returns>
		private static string ValidateAndFormat(string value, string fieldTitle)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(
					$"{fieldTitle} не может быть пустым");
			}

			bool isRussian = Regex.IsMatch(value, RussianPattern);
			bool isEnglish = Regex.IsMatch(value, EnglishPattern);

			if (!isRussian && !isEnglish)
			{
				throw new ArgumentException(
					$"{fieldTitle} может содержать только русские или " +
					$"только английские буквы. Дефис и пробел допустимы.");
			}

			TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
			return textInfo.ToTitleCase(value.ToLowerInvariant());
		}

		/// <summary>
		/// Проверяет, что имя и фамилия написаны на одном языке.
		/// </summary>
		/// <param name="name">Имя</param>
		/// <param name="surname">Фамилия</param>
		private static void CheckLanguage(string name, string surname)
		{
			if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname))
			{
				return;
			}

			bool isNameRussian = Regex.IsMatch(name, RussianPattern);
			bool isSurnameRussian = Regex.IsMatch(surname, RussianPattern);

			if (isNameRussian != isSurnameRussian)
			{
				throw new ArgumentException(
					"Язык имени и фамилии не совпадает. " +
					"Они должны быть на одном языке.");
			}
		}
	}
}

