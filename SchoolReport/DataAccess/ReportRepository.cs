using Microsoft.Win32;
using SchoolReport.Helpers;
using SchoolReport.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Xml.Linq;

namespace SchoolReport.DataAccess
{
    public class ReportRepository
    {
        private SQLiteCommand cmd = new SQLiteCommand();
        private ConnectionString conn = new ConnectionString();

        public static List<Discipline> DisciplineList;
        public static List<Classroom> ClassroomList;
        public static List<Niveau> NiveauList;
        public ReportRepository()
        {
            var doc = XDocument.Load(@"..\..\Data\discipline_data.xml");
            DisciplineList = new List<Discipline>((from item in doc.Descendants("matiere")
                                                    select new Discipline()
                                                    {
                                                        DisplayName = item.Attribute("displayname").Value,
                                                    }).ToList());
            var doc2 = XDocument.Load(@"..\..\Data\classroom_data.xml");
            ClassroomList = new List<Classroom>((from item in doc2.Descendants("classroom")
                                                    select new Classroom()
                                                    {
                                                        DisplayName = item.Attribute("displayname").Value,
                                                    }).ToList());
            var doc3 = XDocument.Load(@"..\..\Data\Coefficient.xml");
            NiveauList = new List<Niveau>((from item in doc3.Descendants("niveau")
                                           select new Niveau()
                                           {
                                               DisplayName = item.Attribute("displayname").Value,
                                               Discipline = (from d in item.Element("disciplines").Elements("discipline")
                                                             select new Discipline()
                                                             {
                                                                 DisplayName = d.Attribute("displayname").Value,
                                                                 Coefficient = Convert.ToInt32(d.Attribute("coefficient").Value)
                                                             }).ToList()
                                           }).ToList());
            //foreach (var item in NiveauList)
            //{
            //    //Console.WriteLine(item.DisplayName);
            //    if(item.DisplayName == "6ème")
            //    {
            //        foreach (var item1 in item.Discipline)
            //        {
            //            if(item1.DisplayName == "Anglais")
            //                Console.WriteLine(item1.Coefficient);
            //            //Console.WriteLine(item1.DisplayName + "---" + item1.Coefficient);
            //        }
            //    }
            //}
            //var c = from cs in NiveauList
            //        where cs.DisplayName == "4ème" (
            //        from ts in cs.Discipline 
            //        where ts.DisplayName == "Arabe"
            //        select ts.Coefficient);
        }
        public List<Discipline> GetDiscipline()
        {
            return DisciplineList;
        }
        public List<Classroom> GetClassroom()
        {
            return ClassroomList;
        }
        public List<Niveau> GetNiveau()
        {
            return NiveauList;
        }
        int c;
        public int GetCoefficient(string i_niveau, string i_discipline)
        {
            foreach (var item in NiveauList)
            {
                if (item.DisplayName == i_niveau)
                {
                    foreach (var item1 in item.Discipline)
                    {
                        if (item1.DisplayName == i_discipline)
                            c = item1.Coefficient;
                    }
                }
            }
            return c;
        }
        public void AddRange(Evaluation evaluation)
        {
            string query = $"INSERT INTO Evaluation(register_id,class_note,composition_note,classroom,level,subject,Moyenne) VALUES(@rid,@cln,@con,@cl,@le,@su,@mo)";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("rid",evaluation.Student.Register);
            cmd.Parameters.AddWithValue("cln",evaluation.NoteClass);
            cmd.Parameters.AddWithValue("con",evaluation.NoteComposition);
            cmd.Parameters.AddWithValue("cl",evaluation.Classroom);
            cmd.Parameters.AddWithValue("le",evaluation.Niveau);
            cmd.Parameters.AddWithValue("su",evaluation.Matiere);
            cmd.Parameters.AddWithValue("mo",evaluation.NoteSem);
            cmd.Prepare();

            cmd.ExecuteNonQuery();
            conn.CloseConnection();
        } 
        public void AddSchoolInformation(School school)
        {
            string query = $"INSERT OR REPLACE INTO School(status,display_name,phone,email,director_name,direction,inspection,is_replace,ImagePathUrl) VALUES(@st,@di,@ph,@em,@drn,@dir,@insp,@isr,@ipu)";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("st", school.Status);
            cmd.Parameters.AddWithValue("di", school.DisplayName);
            cmd.Parameters.AddWithValue("ph", school.Phone1);
            cmd.Parameters.AddWithValue("em", school.Email);
            cmd.Parameters.AddWithValue("drn", school.Director);
            cmd.Parameters.AddWithValue("dir", school.Direction);
            cmd.Parameters.AddWithValue("insp", school.Inspection);
            cmd.Parameters.AddWithValue("isr", 1);
            cmd.Parameters.AddWithValue("ipu", school.ImagePathUrl);
            cmd.Prepare();

            cmd.ExecuteNonQuery();
            conn.CloseConnection();
        }
        public void AddRangeStudent(Student stud)
        {
            string query = $"INSERT OR REPLACE INTO student(register_id,first_name,last_name,gender,niveau,classroom,increase,full_name) VALUES(@rid,@fn,@ln,@gnd,@niv,@cls,@inc,@fun)";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText= query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("rid",stud.Register);
            cmd.Parameters.AddWithValue("fn","null");
            cmd.Parameters.AddWithValue("ln","null");
            cmd.Parameters.AddWithValue("gnd",stud.Gender);
            cmd.Parameters.AddWithValue("niv",stud.Niveau.DisplayName);
            cmd.Parameters.AddWithValue("cls",stud.Classroom.DisplayName);
            cmd.Parameters.AddWithValue("inc",stud.Increase);
            cmd.Parameters.AddWithValue("fun", stud.FullName);
            cmd.Prepare();

            cmd.ExecuteNonQuery();
            conn.CloseConnection();
        }
        public void AddRangeTeacher(Teacher teach)
        {
            string query = $"INSERT INTO Teacher(full_name,level,classroom) VALUES(@fn,@lev,@cls)";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText= query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("fn", teach.FullName);
            cmd.Parameters.AddWithValue("lev",teach.Niveau.DisplayName);
            cmd.Parameters.AddWithValue("cls",teach.Niveau.Classroom.DisplayName);

            cmd.ExecuteNonQuery();
            conn.CloseConnection();
        }
        public void DeleteTeacher()
        {
            string query = $"DELETE FROM Teacher";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText= query;
            cmd.CommandType = CommandType.Text;

            cmd.ExecuteNonQuery();
            conn.CloseConnection();
        }
        public List<Student> GetStudentFromClassroom(string i_level, string i_classroom)
        {
            var listOfStudent = new List<Student>();
            string query = $"SELECT * FROM student WHERE niveau=@niv AND classroom=@cls";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("niv", i_level);
            cmd.Parameters.AddWithValue("cls", i_classroom);

            SQLiteDataReader dt = cmd.ExecuteReader();
            while (dt.Read())
            {
                Student std = new Student()
                {
                    Register = dt.GetString(1),
                    FirstName = dt.GetString(2),
                    LastName= dt.GetString(3),
                    Gender = dt.GetString(4),
                    Niveau = new Niveau() { DisplayName = dt.GetString(5) },
                    Classroom = new Classroom() { DisplayName = dt.GetString(6) },
                    Increase = dt.GetString(7),
                    FullName= dt.GetString(8)
                };
                listOfStudent.Add(std);
            }
            dt.Close();
            conn.CloseConnection();
            return listOfStudent;
        }
        public ObservableCollection<Student> GetAllStudent()
        {
            var listOfStudent = new ObservableCollection<Student>();
            var query = $"SELECT * FROM student";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            SQLiteDataReader dt = cmd.ExecuteReader();
            while (dt.Read())
            {
                Student st = new Student()
                {
                    Register = dt.GetString(1),
                    FirstName = dt.GetString(2),
                    LastName = dt.GetString(3),
                    Gender = dt.GetString(4),
                    Niveau = new Niveau() { DisplayName = dt.GetString(5) },
                    Classroom = new Classroom() { DisplayName = dt.GetString(6) },
                    Increase = dt.GetString(7),
                    FullName = dt.GetString(8)
                };
                listOfStudent.Add(st);
            }
            dt.Close();
            conn.CloseConnection();
            return listOfStudent;
        }
        public ObservableCollection<Teacher> GetAllTeacher()
        {
            var listOfTeacher = new ObservableCollection<Teacher>();
            var query = $"SELECT * FROM Teacher";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            SQLiteDataReader ts = cmd.ExecuteReader();
            while (ts.Read())
            {
                Teacher t = new Teacher()
                {
                    FullName = ts.GetString(1), 
                    Niveau = new Niveau()
                    {
                        DisplayName = ts.GetString(2),
                        Classroom = new Classroom() 
                        { 
                            DisplayName = ts.GetString(3) 
                        },
                    }
                };
                listOfTeacher.Add(t);
            }
            ts.Close();
            conn.CloseConnection();
            return listOfTeacher;
        }
        public Teacher GetTeacherFromClassroom(string i_level, string i_class)
        {
            Teacher teach = new Teacher();
            string query = $"SELECT * FROM Teacher WHERE level=@lev AND classroom=@cls";
            cmd.Connection = conn.OpenConnection(); 
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("lev", i_level);
            cmd.Parameters.AddWithValue("cls", i_class);
            SQLiteDataReader dt = cmd.ExecuteReader();
            while (dt.Read())
            {
                teach.FullName = dt.GetString(1);
                teach.Niveau = new Niveau()
                {
                    DisplayName = dt.GetString(2),
                    Classroom= new Classroom()
                    {
                        DisplayName = dt.GetString(3),
                    }
                };
            }

            dt.Close();
            conn.CloseConnection();
            return teach;
        }
        public School GetSchoolInformation()
        {
            School sch = new School();
            string query = $"SELECT * FROM School";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            SQLiteDataReader dt = cmd.ExecuteReader();
            while (dt.Read())
            {
                sch.Status = dt.GetString(1).ToUpper();
                sch.DisplayName = dt.GetString(2).ToUpper();
                sch.Phone1 = dt.GetString(3);
                sch.Email = dt.GetString(4);
                sch.Director = dt.GetString(5);
                sch.Direction= dt.GetString(6);
                sch.Inspection= dt.GetString(7);
                sch.ImagePathUrl= dt.GetString(9);
            }
            dt.Close();
            conn.CloseConnection();
            return sch;
        }
        public List<Evaluation> GetEvaluations(int i_register_id)
        {
            var listOfEvaluation = new List<Evaluation>();
            string query = $"SELECT * FROM Evaluation WHERE register_id=@id";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("id", i_register_id);

            SQLiteDataReader dt = cmd.ExecuteReader();
            while (dt.Read())
            {
                Evaluation eva = new Evaluation()
                {
                    NoteClass = dt.GetDouble(2),
                    NoteComposition = dt.GetDouble(3),
                    Niveau = dt.GetString(4),
                    Classroom = dt.GetString(5),
                    Matiere = dt.GetString(6),
                    Coef = GetCoefficient(dt.GetString(5), dt.GetString(6))
                };
                listOfEvaluation.Add(eva);
            }
            dt.Close();
            conn.CloseConnection();
            return listOfEvaluation;
        }
        public List<Evaluation> GetEvaluations(string i_level, string i_class)
        {
            var listOfEvaluation = new List<Evaluation>();
            string query = $"SELECT *,rank() OVER(PARTITION BY subject ORDER BY Moyenne DESC) rank FROM Evaluation WHERE level=@lev AND classroom=@cl ORDER BY subject ASC";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("lev", i_level);
            cmd.Parameters.AddWithValue("cl", i_class);

            SQLiteDataReader dt = cmd.ExecuteReader();
            while (dt.Read())
            {
                Evaluation eva = new Evaluation()
                {
                    Student = new Student(dt.GetString(1)),
                    NoteClass = dt.GetDouble(2),
                    NoteComposition = dt.GetDouble(3),
                    Niveau = dt.GetString(4),
                    Classroom = dt.GetString(5),
                    Matiere = dt.GetString(6),
                    Coef = GetCoefficient(dt.GetString(5), dt.GetString(6)),
                    Rank = dt.GetInt32(8) +""+ GetRank(dt.GetInt32(8))
                };
                listOfEvaluation.Add(eva);
            }
            dt.Close();
            conn.CloseConnection();
            return listOfEvaluation;
        }
        private string GetRank(int i_number)
        {
            if (i_number == 1)
                return "er";
            else
                return "ème";
        }
        public List<Evaluation> GetEvaluationByStudentId(string id, string i_level, string i_class)
        {
            var listOfEvaluation = new List<Evaluation>();
            var list = GetEvaluations(i_level,i_class).Where(e => e.Student.Register.Equals(id)).ToList();
            return list;
        }


		/// /////////////////////////////////////////////////////////////////// 
		/// ///////////////////////////////////////////////////////////////////
		/// ///////////////////////////////////////////////////////////////////
		/// ///////////////////////////////////////////////////////////////////
		public List<Evaluation> GetEvaluationsS1(string i_level, string i_class)
		{
			var listOfEvaluation = new List<Evaluation>();
			string query = $"SELECT *,rank() OVER(PARTITION BY subject ORDER BY Moyenne DESC) rank FROM EvaluationSOne WHERE level=@lev AND classroom=@cl ORDER BY subject ASC";
			cmd.Connection = conn.OpenConnection();
			cmd.CommandText = query;
			cmd.CommandType = CommandType.Text;

			cmd.Parameters.AddWithValue("lev", i_level);
			cmd.Parameters.AddWithValue("cl", i_class);

			SQLiteDataReader dt = cmd.ExecuteReader();
			while (dt.Read())
			{
				Evaluation eva = new Evaluation()
				{
					Student = new Student(dt.GetString(1)),
					NoteClass = dt.GetDouble(2),
					NoteComposition = dt.GetDouble(3),
					Niveau = dt.GetString(4),
					Classroom = dt.GetString(5),
					Matiere = dt.GetString(6),
					Coef = GetCoefficient(dt.GetString(5), dt.GetString(6)),
					Rank = dt.GetInt32(8) + "" + GetRank(dt.GetInt32(8))
				};
				listOfEvaluation.Add(eva);
			}
			dt.Close();
			conn.CloseConnection();
			return listOfEvaluation;
		}

		public List<Evaluation> GetEvaluationByStudentIdS1(string id, string i_level, string i_class)
		{
			var listOfEvaluation = new List<Evaluation>();
			var list = GetEvaluationsS1(i_level, i_class).Where(e => e.Student.Register.Equals(id)).ToList();
			return list;
		}
		/// /////////////////////////////////////////////////////////////////// 
		/// /////////////////////////////////////////////////////////////////// 
		/// /////////////////////////////////////////////////////////////////// 
		/// /////////////////////////////////////////////////////////////////// 
		/// /////////////////////////////////////////////////////////////////// 
		/// ///////////////////////////////////////////////////////////////////


		public ObservableCollection<Evaluation> GettAllEvaluationAndStudent()
        {
            var listStudenAndEvaluation = new ObservableCollection<Evaluation>();
            var query = $"SELECT student.register_id,student.first_name,student.last_name,student.niveau,student.classroom,Evaluation.class_note,Evaluation.composition_note,Evaluation.subject,student.full_name FROM Evaluation,student WHERE Evaluation.register_id = student.register_id;";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            SQLiteDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Evaluation stEva = new Evaluation()
                {
                    Student = new Student()
                    {
                        Register = dr.GetString(0),
                        FirstName = dr.GetString(1),
                        LastName = dr.GetString(2),
                        FullName = dr.GetString(8),
                        Niveau = new Niveau()
                        {
                            DisplayName = dr.GetString(3),
                            Classroom = new Classroom()
                            {
                                DisplayName = dr.GetString(4),
                            },
                        },
                    },
                    NoteClass = dr.GetDouble(5),
                    NoteComposition = dr.GetDouble(6),
                    Matiere = dr.GetString(7),
                };
                listStudenAndEvaluation.Add(stEva);
            }
            dr.Close();
            conn.CloseConnection();
            return listStudenAndEvaluation;
        }
        public bool CheckCoursForClassAndLevel(string i_level, string i_classe, string i_cours)
        {
            string query = $"select * from Evaluation where classroom=@cls and level=@level and subject=@subj";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("cls", i_classe);
            cmd.Parameters.AddWithValue("level", i_level);
            cmd.Parameters.AddWithValue("subj", i_cours);
            object obj = cmd.ExecuteScalar();
            conn.CloseConnection();
            if (Convert.ToInt32(obj) > 0)
                return true;
            return false;
            //dr.Close();
            //conn.CloseConnection();
        }

        //public List<Student> GetStudents(Niveau i_niveau)
        //{
        //    var lis = new List<Student>();
        //    string query = $"SELECT * FROM Student WHERE level='6ème' AND classroom='A'";
        //    cmd.Connection = conn.OpenConnection();
        //    cmd.CommandText = query;
        //    cmd.CommandType = CommandType.Text;

        //    SQLiteDataReader dt = cmd.ExecuteReader();
        //    while (dt.Read())
        //    {
        //        Student eva = new Student()
        //        {
        //            //NoteClass = dt.GetDouble(2),
        //            //NoteComposition = dt.GetDouble(3),
        //            //Niveau = dt.GetString(4),
        //            //Classroom = dt.GetString(5),
        //            //Matiere = dt.GetString(6),
        //            //Coef = GetCoefficient(dt.GetString(5), dt.GetString(6)),
        //            //Rank = dt.GetInt32(8)
        //        };
        //        lis.Add(eva);
        //    }
        //    return lis;
        //}
        public ObservableCollection<Evaluation> GettEditionEvaluation(string i_level, string i_classe)
        {
            var listStudenAndEvaluation = new ObservableCollection<Evaluation>();
            var query = $"SELECT * FROM Evaluation where classroom=@cls and level=@level group by subject;";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("cls", i_classe);
            cmd.Parameters.AddWithValue("level", i_level);

            SQLiteDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Evaluation stEva = new Evaluation()
                {
                    Student = new Student()
                    {
                        Niveau = new Niveau()
                        {
                            DisplayName = dr.GetString(5),
                            Classroom = new Classroom()
                            {
                                DisplayName = dr.GetString(4),
                            },
                        },
                    },
                    Matiere = dr.GetString(6),
                };
                listStudenAndEvaluation.Add(stEva);
            }
            dr.Close();
            conn.CloseConnection();
            return listStudenAndEvaluation;
        }

        public void DeleteCoursFromDatabase(string i_level, string i_classe, string i_cours)
        {

            string query = $"delete from Evaluation where classroom=@cls and level=@level and subject=@subj";
            cmd.Connection = conn.OpenConnection();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("cls", i_classe);
            cmd.Parameters.AddWithValue("level", i_level);
            cmd.Parameters.AddWithValue("subj", i_cours);

            cmd.ExecuteNonQuery();            
            conn.CloseConnection();
        }
    }
}
