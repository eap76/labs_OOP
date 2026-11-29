namespace lab_1.PersonLibrary
{
	/// <summary>
	/// Класс, описывающий человека
	/// Хранит имя, фамилию, возраст, пол
	/// Выполняет проверку данных о человеке
	/// </summary>
	public class Person
	{

		private string _firstName;
		private string _lastName;
		private int _age;
		private Gender _gender;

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
	}
}

