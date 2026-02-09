using System;
using System.Collections.Generic;
using System.Linq;

namespace PhoneBook;

class Program
{
    static void Main(string[] args)
    {
        //  создаём пустой список с типом данных Contact
        var phoneBook = new List<Contact>();

        // добавляем контакты
        phoneBook.Add(new Contact("Игорь", "Николаев", 79990000001, "igor@example.com"));
        phoneBook.Add(new Contact("Сергей", "Довлатов", 79990000010, "serge@example.com"));
        phoneBook.Add(new Contact("Анатолий", "Карпов", 79990000011, "anatoly@example.com"));
        phoneBook.Add(new Contact("Валерий", "Леонтьев", 79990000012, "valera@example.com"));
        phoneBook.Add(new Contact("Сергей", "Брин", 799900000013, "serg@example.com"));
        phoneBook.Add(new Contact("Иннокентий", "Смоктуновский", 799900000013, "innokentii@example.com"));

        phoneBook = phoneBook.OrderBy(x => x.Name).ThenBy(x => x.LastName).ToList();//сортировка
        
        while (true)
        {
            int pageNum = 0;
            Console.WriteLine("Введите номер страницы(1-" + (phoneBook.Count / 2) + ")");
            
            try
            {
                pageNum = Convert.ToInt32(Console.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Введено некорректное значение");
                continue;
            }

            if (pageNum > (phoneBook.Count / 2) || pageNum < 1)
            {
                Console.WriteLine("Введено некорректное значение");
                continue;
            }

            var page = phoneBook.Skip(2 * (pageNum - 1)).Take(2).ToList();//выборка
            foreach (var item in page)
                Console.WriteLine(item.ToString());
        }
    }
}
public class Contact // модель класса
{
    public Contact(string name, string lastName, long phoneNumber, String email) // метод-конструктор
    {
        Name = name;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    public String Name { get; }
    public String LastName { get; }
    public long PhoneNumber { get; }
    public String Email { get; }

    public override string ToString()
    {
        return Name + " " + LastName + " - " + PhoneNumber;
    }
}
