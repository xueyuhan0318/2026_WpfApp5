namespace _2026_WpfApp5
{
    internal class Student
    {
        public String StudentID { get; set; }
        public String StudentName { get; set; }
        public override string ToString()
        {
            return $"{ StudentID}  {StudentName}";
        }
    }
}
