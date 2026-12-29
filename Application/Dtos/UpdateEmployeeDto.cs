namespace Application.Dtos

{
    public class UpdateEmployeeDto
    {
        public required Guid Id {get; set;}
        public required string FirstName {get; set;}
        public required string LastName {get; set;}
        public required string Email {get; set;}
        public required string Phone {get; set;}
        public required string Gender {get; set;}
        public required string City {get; set;}
        public required string Street {get; set;}
        public required int Age {get; set;}
        public required DateOnly BirthDate {get; set;}
    }
}