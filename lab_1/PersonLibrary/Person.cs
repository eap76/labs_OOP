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
		private string _firstName;
		private string _lastName;
		private int _age;
		private Gender _gender;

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
		}

		/// <summary>
		/// Возвращает фамилию человека
		/// </summary>
		public string LastName
		{
			get { return _lastName; }
		}

		/// <summary>
		/// Возвращает возраст человека
		/// </summary>
		public int Age
		{
			get { return _age; }
		}

		/// <summary>
		/// Возвращает пол человека
		/// </summary>
		public Gender Gender
		{
			get { return _gender; }
		}

		/// <summary>
		/// Читает данные о человеке с клавиатуры и создает нового человека
		/// </summary>
		/// <returns>Новый объект</returns>
		public static Person ReadFromConsole()
		{
			Console.Write("Введите имя: ");
			string firstName = Console.ReadLine();

			Console.Write("Введите фамилию: ");
			string lastName = Console.ReadLine();

			Console.Write("Введите возраст: ");
			int age = int.Parse(Console.ReadLine());

			Console.Write("Введите пол (М - мужской, Ж - женский): ");
			string genderInput = Console.ReadLine();

			// Приводим к верхнему регистру
			Gender gender = genderInput.ToUpper() == "М"
				? Gender.Male : Gender.Female;

			return new Person(firstName, lastName, age, gender);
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
	}
}

