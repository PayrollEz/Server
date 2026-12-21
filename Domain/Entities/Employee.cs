using System;
using System.Data.SqlTypes;
using Utils.Validators;

public class Employee {
    public Guid Id {get; private set;}
    public string FirstName {get; private set;}
    public string LastName {get; private set;}
    public string Email {get; private set;}
    public string Phone {get; private set;}
    public string Gender {get; private set;}
    public string City {get; private set;}
    public string  Street {get; private set;}
    public int Age {get; private set;}
    public DateOnly BirthDate {get; private set;}

    // Constructor
    public Employee(string firstName, string lastName, string email, string phone, string gender, string city, string street, int age, DateOnly birthDate)
    {
        Validate(firstName, lastName, email, phone, gender, city, street, age, birthDate);

        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Gender = gender;
        City = city;
        Street = street;
        Age = age;
        BirthDate = birthDate;
    }

    // Update
    public void Update(string firstName, string lastName, string email, string phone, string gender, string city, string street, int age, DateOnly birthDate)
    {
        Validate(firstName, lastName, email, phone, gender, city, street, age, birthDate);
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Gender = gender;
        City = city;
        Street = street;
        Age = age;
        BirthDate = birthDate;
    }

    // Validate
    private void Validate(string firstName, string lastName, string email, string phone, string gender, string city, string street, int age, DateOnly birthDate)
    {
        Validators.ValidateString(firstName, 2, 30);
        Validators.ValidateString(lastName, 2, 30);
        Validators.ValidateEmail(email);
        Validators.ValidatePhone(phone);
        Validators.ValidateString(gender, 4, 6);
        Validators.ValidateString(city, 3, 50);
        Validators.ValidateString(street, 3, 150);
        Validators.ValidateInt(age, 18, 60);
        Validators.ValidateDate(birthDate);
    }
}