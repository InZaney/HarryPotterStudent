using System.ComponentModel.DataAnnotations;
using System.Net.Cache;

namespace HarryPotterStudent
{
    /// <summary>
    /// Represent a student in the Harry Potter universe.
    /// </summary>
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        /// <summary>
        /// Each element in the list represents a student name. The name is in "LastName, FirstName" format. List is sorted by LastName in Ascending order.
        /// </summary>
        public List<string> StudentNames { get; set; } = [];

        /// <summary>
        /// The Hogwarts house to which the student belongs. It can be one of the following: Gryffindor, Hufflepuff, Ravenclaw, or Slytherin.
        /// </summary>
        [Required]
        [MaxLength(20)]
        public required string HogwartsHouse { get; set; }

        /// <summary>
        /// The age of the student. It must be a positive integer between 11 and 18, inclusive.
        /// </summary>
        [Required]
        [Range(11, 18)]
        public int Age { get; set; }

        /// <summary>
        /// What year the student is in at Hogwarts. It must be a positive integer between 1 and 7, inclusive
        /// </summary>
        [Required]
        [Range(1, 7)]
        public int StudentYear { get; set; }

        /// <summary>
        /// The type of wood used to make the student's wand. It can be one of the following: Holly, Yew, Oak, Willow, Elder, Vine Wood, or Mahogany.
        /// This property is optional and can be null if the wand wood type is unknown.
        /// </summary>
        [MaxLength(15)]
        public string? WandWood { get; set; }

        /// <summary>
        /// The core material of the student's wand. It can be one of the following: Phoenix Feather, Dragon Heartstring, Unicorn Hair, Veela Hair, or Thestral Tail Hair.
        /// This property is optional and can be null if the wand core type is unknown.
        /// </summary>
        [MaxLength(30)]
        public string? WandCore { get; set; }

        /// <summary>
        /// Validates the properties of the Student object to ensure they meet the specified constraints.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void Validation()
        {
            int num = Age;
            if (num < 11 || num > 18)
            {
                throw new ArgumentOutOfRangeException("Age must be between 11 and 18");
            }

            int year = StudentYear;
            if (year < 1 || year > 7)
            {
                throw new ArgumentOutOfRangeException("StudentYear must be between 1 and 7");
            }

        }
    }
}
