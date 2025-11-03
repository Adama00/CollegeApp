namespace CollegeApp.Models
{
    public static class CollegeRepository
    {
        public static List<Student> Students { get; set; } = new List<Student>() 
        {  new Student { Id = 1, StudentName = "Ruth", Email = "sktadama@gmail.com", Address = "North Legon" },
           new Student { Id = 2, StudentName = "Portia", Email = "portiaazamah@gmail.com", Address = "North Legon" }
        };
    }
}
