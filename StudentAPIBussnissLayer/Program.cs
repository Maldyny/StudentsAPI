using Microsoft.VisualBasic.FileIO;
using StudentAPIdataAccessLayer;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
namespace StudentAPIbussinssLayer
{
    public class Student
    {

        public enum enMode { AddNew = 1, Update = 2 };

        private enMode _Mode = enMode.AddNew;


        public StudentDTO SDTO
        {
            get
            {
                return (new StudentDTO(this.ID, this.Name, this.Age, this.Grade));
            }
        }
        public Student(StudentDTO studentdto, enMode mode = enMode.AddNew)
        {
            this.ID = studentdto.Id;
            this.Name = studentdto.Name;
            this.Grade = studentdto.Grade;
            this.Age = studentdto.Age;
            _Mode = mode;
        }
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public int Grade { get; set; }




        static public List<StudentDTO> GetAllStudents()
        {
            return StudentData.GetAllStudent();


        }

        static public List<StudentDTO> GetPassedStudent()
        {
            return StudentData.GetPassedStudents();
        }

        static public double? GetAvg()
        {
            return StudentData.GetAvg();
        }

       static public Student? GetStudentbyID(int ID)
        {
            StudentDTO? SDTO = StudentData.GetStudentByID(ID);

            if(SDTO == null )
                return null;

            return new Student(SDTO, enMode.Update);
        }

        private bool _AddNewStudent()
        {
            this.ID = StudentData.AddNewStudent(SDTO);

            return (this.ID != -1);
        }

        private bool _UpdateStudent()
        {
            return StudentData.UpdateStudent(SDTO);
        }

        static public bool Delete(int Id)
        {
            return StudentData.DeleteStudent(Id);
        }
        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                if(_AddNewStudent())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                   else
                   {
                        return false;
                   }
                case enMode.Update:
                    return _UpdateStudent();

                default:
                    return false;
            }
        }

    }
}