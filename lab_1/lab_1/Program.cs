using System;
using lab_1.PersonLibrary;

namespace lab_1
{
	/// <summary>
	/// Главный класс программы
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Точка входа в программу
		/// </summary>
		public static void Main()
		{
			// 3a. Создаем два списка по 3 человека
			PersonList list1 = new PersonList();
			PersonList list2 = new PersonList();

			list1.Add(new Person("Иван", "Иванов", 25, Gender.Male));
			list1.Add(new Person("Анна", "Петрова", 30, Gender.Female));
			list1.Add(new Person("Сергей", "Сидоров", 40, Gender.Male));

			list2.Add(new Person("Елена", "Смирнова", 22, Gender.Female));
			list2.Add(new Person("Дмитрий", "Кузнецов", 35, Gender.Male));
			list2.Add(new Person("Ольга", "Попова", 28, Gender.Female));

			// 3b. Выводим содержимое каждого списка
			Console.WriteLine("Список 1");
			PrintList(list1);

			Console.WriteLine("\nСписок 2");
			PrintList(list2);

			PauseConsole();

			// 3c. Добавляем нового человека в первый список
			Console.WriteLine("\nДобавление нового человека в Список 1");
			Person newPerson = new Person("Алексей", "Новиков", 19, Gender.Male);
			list1.Add(newPerson);
			Console.WriteLine($"Добавлен: {newPerson.FirstName} {newPerson.LastName}");
			PrintList(list1);

			PauseConsole();

			// 3d. Копируем второго человека из первого списка в конец второго
			Console.WriteLine("\n3d. Копирование человека из Списка 1 в Список 2");
			Person personToCopy = list1.GetAt(1); // Берем второго (Анну)
			list2.Add(personToCopy);
			Console.WriteLine($"Скопирован: {personToCopy.FirstName} " +
				$"{personToCopy.LastName}");
			Console.WriteLine("Проверка: этот же человек есть в обоих списках:");
			
			Console.WriteLine("\nСписок 1:");
			PrintList(list1);

			Console.WriteLine("\nСписок 2:");
			PrintList(list2);

			PauseConsole();

			// 3e. Удаляем второго человека из первого списка
			Console.WriteLine("\n3e. Удаление второго человека из Списка 1");
			list1.Remove(personToCopy);
			Console.WriteLine($"Удален из Списка 1: " +
				$" {personToCopy.FirstName} {personToCopy.LastName}");
			Console.WriteLine("Проверка: удаление из первого списка " +
				"не удалило его во втором.");
			
			Console.WriteLine("\nСписок 1 после удаления:");
			PrintList(list1);

			Console.WriteLine("\nСписок 2 после удаления:");
			PrintList(list2);

			PauseConsole();

			// 3f. Очищаем второй список
			Console.WriteLine("\n3f. Очистка Списка 2");
			list2.Clear();
			Console.WriteLine($"Количество элементов в Списке 2 " +
				"после очистки: {list2.Count}");
			Console.WriteLine("\nСписок 2 после очистки:");
			PrintList(list2);

			PauseConsole();

			// 4. Демонстрация ввода и вывода
			Console.WriteLine("\n4. Демонстрация ввода с клавиатуры");

			Person consolePerson = Person.ReadFromConsole();

			Console.WriteLine("\nВы ввели:");
			consolePerson.PrintToConsole();

			PauseConsole();

			// 5. Демонстрация генерации случайных людей
			Console.WriteLine("\n5. Генерация случайных людей:");

			for (int i = 0; i < 5; i++)
			{
				Person randomPerson = Person.GetRandomPerson();
				randomPerson.PrintToConsole();
			}

			PauseConsole();

			Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу для выхода...");
			Console.ReadKey();
		}

		/// <summary>
		/// Метод для вывода списка на экран
		/// </summary>
		/// <param name="list">Список для вывода</param>
		private static void PrintList(PersonList list)
		{
			if (list.Count == 0)
			{
				Console.WriteLine("  Список пуст");
				return;
			}

			for (int i = 0; i < list.Count; i++)
			{
				Person p = list.GetAt(i);
				string genderStr = p.Gender == Gender.Male ? "Мужской" : "Женский";

				Console.WriteLine($"[{i}] {p.LastName} {p.FirstName}, " +
					$"Возраст: {p.Age}, Пол: {genderStr}");
			}
		}

		/// <summary>
		/// Метод ожидания нажатия клавиши
		/// </summary>
		private static void PauseConsole()
		{
			Console.WriteLine("\nНажмите любую клавишу для продолжения...");
			Console.ReadKey();
		}
	}
}