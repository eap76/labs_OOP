namespace lab_1.PersonLibrary
{
	/// <summary>
	/// абстракцию списка, содержащего объекты класса Person
	/// Реализован на основе  массива
	/// </summary>
	public class PersonList
	{
		/// <summary>
		/// Начальная вместимость массива
		/// </summary>
		private const int DefaultCapacity = 4;

		/// <summary>
		/// Коэффициент расширения массива
		/// </summary>
		private const int GrowthFactor = 2;

		/// <summary>
		/// Массив для хранения элементов списка
		/// Размер массива может превышать фактическое количество
		/// </summary>
		private Person[] _persons;

		/// <summary>
		/// Фактическое количество элементов в списке
		/// </summary>
		private int _count;

		/// <summary>
		/// Создает новый список элементов
		/// </summary>
		public PersonList()
		{
			_persons = new Person[DefaultCapacity];
			_count = 0;
		}

		/// <summary>
		/// Добавляет человека в список
		/// </summary>
		/// <param name="person">Добавляемый человек</param>
		public void Add(Person person)
		{
			if (person == null)
			{
				throw new ArgumentNullException(nameof(person), 
					"Человек не может быть null.");
			}

			// Если массив заполнен, увеличиваем его размер
			if (_count == _persons.Length)
			{
				ResizeArray(_persons.Length * GrowthFactor);
			}

			_persons[_count] = person;
			_count++;
		}

		/// <summary>
		/// Удаляет человека из списка
		/// </summary>
		/// <param name="person">Человек, которого нужно удалить</param>
		/// <returns>true, если удаление прошло успешно; иначе false</returns>
		public bool Remove(Person person)
		{
			int index = IndexOf(person);
			if (index == -1)
			{
				return false;
			}

			RemoveAt(index);
			return true;
		}

		/// <summary>
		/// Удаляет человека из списка по указанному индексу
		/// </summary>
		/// <param name="index">Индекс для удаления.</param>
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= _count)
			{
				throw new ArgumentOutOfRangeException(nameof(index),
					"Индекс вне диапазона.");
			}

			// Сдвигаем все элементы после удаляемого на одну позицию влево
			for (int i = index; i < _count - 1; i++)
			{
				_persons[i] = _persons[i + 1];
			}

			_count--;
			_persons[_count] = null; // Обнуляем последнюю ячейку массива

			// Уменьшаем массив, если элементов стало меньше 1/4 от вместимости
			if (_persons.Length > DefaultCapacity && _count < _persons.Length / 4)
			{
				ResizeArray(_persons.Length / GrowthFactor);
			}
		}

		/// <summary>
		/// Возвращает индекс человека, если он есть в списке
		/// </summary>
		/// <param name="person">Искомый человек</param>
		/// <returns>Индекс элемента или -1, если элемент не найден</returns>
		public int IndexOf(Person person)
		{
			for (int i = 0; i < _count; i++)
			{
				if (_persons[i] == person)
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>
		/// Очищает список
		/// </summary>
		public void Clear()
		{
			_persons = new Person[DefaultCapacity];
			_count = 0;
		}

		/// <summary>
		/// Возвращает человека по указанному индексу
		/// </summary>
		/// <param name="index">Индекс элемента</param>
		/// <returns>Объект <see cref="Person"/>.</returns>
		public Person GetAt(int index)
		{
			if (index < 0 || index >= _count)
			{
				throw new ArgumentOutOfRangeException(nameof(index),
					"Индекс вне диапазона.");
			}
			return _persons[index];
		}

		/// <summary>
		/// Возвращает количество элементов в списке
		/// </summary>
		public int Count
		{
			get { return _count; }
		}

		/// <summary>
		/// Изменяет размер  массива, сохраняя элементы
		/// </summary>
		/// <param name="newCapacity">Новая вместимость массива</param>
		private void ResizeArray(int newCapacity)
		{
			// Ограничиваем минимальный размер массива
			if (newCapacity < DefaultCapacity)
			{
				newCapacity = DefaultCapacity;
			}

			Person[] newArray = new Person[newCapacity];

			// Копируем только реальные элементы (до _count)
			for (int i = 0; i < _count; i++)
			{
				newArray[i] = _persons[i];
			}

			_persons = newArray;
		}
	}
}
