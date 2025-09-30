using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LinQ_Language_Integrated_Query
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Employee[] employees_1 =
            {
                new Employee() {Number=01,Name="Ala",City="Tunisie",Salary=1500,Sons=new string[] { "Amr","Elyes","Majdi"} },
                new Employee() {Number=02,Name="Ahmed",City="Algérie",Salary=2500, Sons=new string[] { "Hayet","Maha","Ehab"} },
                new Employee() {Number=03,Name="Marwen",City="Maroc",Salary=3500,Sons=new string[] { "Mahmoud","Gamal","Ammar"}  },
                new Employee() {Number=04,Name="Kais",City="Iraq",Salary=4500 },
                new Employee() {Number=05,Name="Raed",City="Qatar",Salary=5500 },
                new Employee() {Number=06,Name="Mariem",City="Iraq",Salary=6500,Sons=new string[] { "Kamal","Adel","Salem"}  },
                new Employee() {Number=07,Name="Ritej",City="Tunisie",Salary=7500 },
                new Employee() {Number=08,Name="Walid",City="Iraq",Salary=8500 },
                new Employee() {Number=09,Name="Achref",City="Tunisie",Salary=9500 },
                new Employee() {Number=10,Name="Said",City="Algérie",Salary=6600 ,Sons=new string[] { "Sami","Rami","Mounir"} },
                new Employee() {Number=11,Name="Wael",City="Iraq",Salary=1500 },
                new Employee() {Number=12,Name="Yasser",City="Maroc",Salary=3500,Sons=new string[] { "Adam","Asmaa","Kareem"}  },
                new Employee() {Number=13,Name="Lamya",City="Algérie",Salary=5500 }
            };

        Employee[] employees_2 =
            {
                new Employee() {Number=01,Name="Ala",City="Tunisie",Salary=1500,Sons=new string[] { "Amr","Elyes","Majdi"} },
                new Employee() {Number=02,Name="Tohami",City="Algérie",Salary=2500, Sons=new string[] { "Hayet","Maha","Ehab"} },
                new Employee() {Number=03,Name="Aizdine",City="Maroc",Salary=3500,Sons=new string[] { "Mahmoud","Gamal","Ammar"}  },
                new Employee() {Number=04,Name="Haykal",City="Iraq",Salary=4500 }
            };

        Phones[] phones = {
                new Phones() {Number=01,Phone="123456789"},
                new Phones() {Number=02,Phone="987654321"},
                new Phones() {Number=03,Phone="147258369"},
                new Phones() {Number=04,Phone="963852741"},
                new Phones() {Number=05,Phone="987321456"},
                new Phones() {Number=06,Phone="456321789"},
                new Phones() {Number=07,Phone="951846237"},
                new Phones() {Number=04,Phone="753916248"},
                new Phones() {Number=03,Phone="684253179"},
                new Phones() {Number=02,Phone="145236987"},
                new Phones() {Number=01,Phone="748596312"},
                new Phones() {Number=04,Phone="793182645"},
                new Phones() {Number=05,Phone="283719645"},
                new Phones() {Number=09,Phone="213695874"},
                new Phones() {Number=01,Phone="021458637"},
                new Phones() {Number=09,Phone="985014725"}
        };

        private void btnAllData_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            /*var all = from emps in employees_1
                      select new
                      {
                          emps.Number,
                          emps.Name,
                          emps.City,
                          emps.Salary
                      };*/

            //////////////Exemple 2//////////////
            /*IEnumerable<Employee> all = from emps in employees_1
                                        select emps;*/

            //////////////Exemple 3//////////////
            var all = from emps in employees_1 select emps;

            lbx.Items.Clear();
            foreach (var x in all)
            {
                lbx.Items.Add(x.Number + " ; " + x.Name + " ; " + x.City + " ; " + x.Salary);
            }
        }

        private void btnWhere_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            /*var Items = from emps in employees_1
                        where emps.Salary >= 4000
                        select emps;*/

            //////////////Exemple 2//////////////
            /*var Items = from emps in employees_1
                        where emps.Salary >= 3000 && emps.City == "Tunisie"
                        select emps;*/

            //////////////Exemple 3//////////////
            /*var Items = from emps in employees_1
                        where emps.Name.Contains("e")
                        select emps;*/

            //////////////Exemple 4//////////////
            var Items = from emps in employees_1
                        where emps.Name.StartsWith("A")
                        select emps;

            lbx.Items.Clear();
            foreach (var x in Items)
            {
                lbx.Items.Add("=> " + x.Number + " * " + x.Name + " * " + x.City + " * " + x.Salary);
            }
        }

        private void btnOrderBy_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            /*var Items = from emps in employees_1
                        orderby emps.Number ascending
                        select emps;*/

            //////////////Exemple 2//////////////
            /*var Items = from emps in employees_1
                        where emps.Name.StartsWith("A")
                        orderby emps.Number descending
                        select emps;*/

            //////////////Exemple 3//////////////
            /*var Items = from emps in employees_1
                        orderby emps.Number descending, emps.Name ascending
                        select emps;*/

            //////////////Exemple 4//////////////
            var Items = from emps in employees_1
                        orderby emps.Name ascending, emps.Number descending
                        select emps;

            lbx.Items.Clear();
            foreach (var x in Items)
            {
                lbx.Items.Add("=> " + x.Number + " * " + x.Name + " * " + x.City + " * " + x.Salary);
            }
        }

        private void btnGroupBy_Click(object sender, EventArgs e)
        {
            var Items = from emps in employees_1
                        where emps.City == "Tunisie" || emps.City == "Algérie"
                        orderby emps.City descending
                        group emps by emps.City;

            lbx.Items.Clear();
            foreach (var x in Items)
            {
                lbx.Items.Add(x.Key);
                foreach (var y in x)
                {
                    lbx.Items.Add("   " + y.Name);
                }
            }
        }

        private void btnNestedQuery_Click(object sender, EventArgs e)
        {
            var Items = from emps in employees_1
                        where emps.Name == "Ala" || emps.Name == "Marwen"
                        from sons in emps.Sons
                        select sons;

            lbx.Items.Clear();
            foreach (var x in Items)
            {
                lbx.Items.Add(x);
            }
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
            var ala = from emps in employees_1
                      join tels in phones
                      on emps.Number equals tels.Number
                      select tels;

            lbx.Items.Clear();
            foreach (var x in ala)
            {
                lbx.Items.Add(x.Number + " >>> " + x.Phone);
            }
        }

        private void btnJoinInto_Click(object sender, EventArgs e)
        {
            var ala = from emps in employees_1
                      join tels in phones
                      on emps.Number equals tels.Number into PhoneData
                      select new { emps, PhoneData };

            lbx.Items.Clear();
            foreach (var x in ala)
            {
                if (x.PhoneData.Count() > 0)
                    lbx.Items.Add(x.emps.Name);
                foreach (var y in x.PhoneData)
                {
                    lbx.Items.Add("   " + y.Phone);
                }
            }
        }

        private void btnDistinct_Click(object sender, EventArgs e)
        {
            var sal = from emps in employees_1
                      select emps.Salary;

            var salNoRepeat = sal.Distinct();

            lbx.Items.Clear();
            foreach (var x in salNoRepeat)
            {
                lbx.Items.Add(x);
            }
            lblCount.Text = lbx.Items.Count.ToString();
        }

        private void ShowSalary()
        {
            var sal = from emps in employees_1
                      select emps.Salary;

            lbx.Items.Clear();
            foreach (var x in sal)
            {
                lbx.Items.Add(x);
            }
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            ShowSalary();
            var SalSum = (from emps in employees_1
                          select emps.Salary).Sum();
            lblCount.Text = SalSum.ToString();
        }

        delegate void Hello();
        delegate void SayHello(string name);
        delegate int SumNum(int num1, int num2);
        delegate int Calc(int num1, int num2);
        private void btnLambda_Click(object sender, EventArgs e)
        {
            Hello h1 = () => MessageBox.Show("Hello World 1", "Message");
            h1();

            Hello h2 = () =>
            {
                MessageBox.Show("Hello World 2 *", "Message");
                MessageBox.Show("Hello World 2 **", "Message");
                MessageBox.Show("Hello World 2 ***", "Message");
            };
            h2();

            SayHello h3 = (myname) =>
            {
                MessageBox.Show("Hello " + myname, "Message");
            };
            h3("Ala");
            h3("Amr");
            h3("Adel");

            SumNum h4 = (mynum1, mynum2) =>
            {
                int res = mynum1 + mynum2;
                MessageBox.Show("Res = " + res, "Message");
                return res;
            };
            h4(4, 5);
            h4(9, 5);

            Calc Sum = (num1, num2) => num1 + num2;
            Calc Sub = (num1, num2) => num1 - num2;
            Calc Multi = (num1, num2) => num1 * num2;
            Calc Div = (num1, num2) => num1 / num2;

            int i1 = Sum(5, 6);
            int i2 = Sub(5, 6);
            int i3 = Multi(5, 6);
            int i4 = Div(5, 6);

            MessageBox.Show("Sum = " + i1.ToString(), "Message");
            MessageBox.Show("Sub = " + i2.ToString(), "Message");
            MessageBox.Show("Multi = " + i3.ToString(), "Message");
            MessageBox.Show("Div = " + i4.ToString(), "Message");

        }

        private void btnDataSet_Click(object sender, EventArgs e)
        {
            DataTable tblEmp = new DataTable("emp");
            tblEmp.Columns.Add("empno", typeof(int));
            tblEmp.Columns.Add("empname");
            tblEmp.Columns.Add("city");
            tblEmp.Columns.Add("salary", typeof(int));

            tblEmp.Rows.Add(111, "Mouad", "Nabeul", 5400);
            tblEmp.Rows.Add(222, "Zaki", "Tunis", 3800);
            tblEmp.Rows.Add(333, "Yassin", "Sousse", 4500);
            tblEmp.Rows.Add(444, "Hamza", "Sfax", 6900);
            tblEmp.Rows.Add(555, "Idriss", "Gafsa", 4100);
            tblEmp.Rows.Add(666, "Karima", "Jendouba", 3600);
            tblEmp.Rows.Add(777, "Fatima", "Sfax", 6500);
            tblEmp.Rows.Add(888, "Mohsin", "Tunis", 3800);
            tblEmp.Rows.Add(999, "Ala", "Nabeul", 5500);
            tblEmp.Rows.Add(100, "Ahmed", "Tunis", 6400);
            tblEmp.Rows.Add(101, "Raed", "Sousse", 5900);
            tblEmp.Rows.Add(102, "Hayet", "Sfax", 6800);
            tblEmp.Rows.Add(103, "Mohamed", "Gafsa", 3300);
            tblEmp.Rows.Add(104, "Ritej", "Jendouba", 7700);
            tblEmp.Rows.Add(105, "Maha", "Sfax", 6800);
            tblEmp.Rows.Add(106, "Amen Allah", "Tunis", 8550);
            tblEmp.Rows.Add(107, "Aziz", "Nabeul", 6100);
            tblEmp.Rows.Add(108, "Hatheim", "Mahdia", 8300);
            tblEmp.Rows.Add(109, "Maysa", "Sousse", 3500);

            DataSet ds = new DataSet();
            ds.Tables.Add(tblEmp);

            var r = from emps in ds.Tables["emp"].AsEnumerable()
                    where emps["empname"].ToString().Contains("a")
                    orderby emps[1] descending
                    select new
                    {
                        Number = emps[0],
                        Name = emps[1],
                        City = emps[2],
                        Salary = emps[3]
                    };

            lbx.Items.Clear();
            foreach (var x in r)
            {
                lbx.Items.Add(x.Number + " ; " + x.Name + " ; " + x.City + " ; " + x.Salary);
            }
        }

        private void btnAliasAllData_Click(object sender, EventArgs e)
        {
            var all = from emps in employees_1
                      select new
                      {
                          EmpNo = emps.Number,
                          EmpName = emps.Name,
                          EmpCity = emps.City,
                          EmpSalary = emps.Salary
                      };

            lbx.Items.Clear();
            foreach (var x in all)
            {
                lbx.Items.Add(x.EmpNo + " ; " + x.EmpName + " ; " + x.EmpCity + " ; " + x.EmpSalary);
            }
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            ShowSalary();
            var SalSum = (from emps in employees_1
                          select emps.Salary).Max();
            lblCount.Text = SalSum.ToString();
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            ShowSalary();
            var SalSum = (from emps in employees_1
                          select emps.Salary).Min();
            lblCount.Text = SalSum.ToString();
        }

        private void btnAvg_Click(object sender, EventArgs e)
        {
            ShowSalary();
            var SalSum = (from emps in employees_1
                          select emps.Salary).Average();
            lblCount.Text = SalSum.ToString();
        }

        private void btnLength_Click(object sender, EventArgs e)
        {
            string[] colors = { "Red", "White", "Orange", "Blue", "Yellow", "Navy", "Green", "Violet", "Black" };
            var colorQuery = from color in colors
                             where color.Length <= 6
                             orderby color
                             select color;

            lbx.Items.Clear();
            foreach (var color in colorQuery)
            {
                lbx.Items.Add(color + " : " + color.Length);
            }
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            var wordsA = "embedded system";
            var wordsB = "embedded system";

            var wordsC = 3.14f;
            var wordsD = 3.14f;

            var wordsE = true;
            var wordsF = true;

            bool match1 = wordsA.Equals(wordsB);
            bool match2 = wordsC.Equals(wordsD);
            bool match3 = wordsE.Equals(wordsF);

            lbx.Items.Clear();
            lbx.Items.Add(match1);
            lbx.Items.Add("========================");
            lbx.Items.Add(match2);
            lbx.Items.Add("========================");
            lbx.Items.Add(match3);
        }

        private void btnAllAny_Click(object sender, EventArgs e)
        {
            List<Employee> EmployeeList = new List<Employee>()
            {
                new Employee() {Number=1,Name="Ala",City="Tunisie",Salary=1400},
                new Employee() {Number=2,Name="Ritej",City="Algérie",Salary=1800},
                new Employee() {Number=3,Name="Marwen",City="Maroc",Salary=3500},
                new Employee() {Number=4,Name="Kais",City="Iraq",Salary=2000 },
                new Employee() {Number=5,Name="Lamya",City="Qatar",Salary=1000 },
            };

            bool checkAll = EmployeeList.All(s => s.Salary <= 2000);
            bool checkAny = EmployeeList.Any(s => s.Salary <= 2000);

            lbx.Items.Clear();
            lbx.Items.Add("=========All=========");
            lbx.Items.Add(checkAll.ToString());
            lbx.Items.Add("=========Any=========");
            lbx.Items.Add(checkAny.ToString());
        }

        private void btnContain_Click(object sender, EventArgs e)
        {
            string[] presidents = { "X", "H", "Real Madrid", "False", "over", "Jack" };

            bool res = presidents.Contains("false");

            lbx.Items.Clear();
            lbx.Items.Add(res);
        }

        private void btnSkip_Click(object sender, EventArgs e)
        {
            int[] numbers = { 10, 9, 8, 7, 6 };
            IEnumerable<int> lastTwo = numbers.Skip(2);     // { 8 , 7, 6 }
            IEnumerable<int> lastThree = numbers.Skip(3);     // { 7, 6 }
            IEnumerable<int> lastFour = numbers.Skip(4);     // { 6 }
            //Fetch All Items Beyond The Third Element
            lbx.Items.Clear();
            foreach (var last in lastTwo)
            {
                lbx.Items.Add(last);
            }
            lbx.Items.Add("===================");
            foreach (var last in lastThree)
            {
                lbx.Items.Add(last);
            }
            lbx.Items.Add("===================");
            foreach (var last in lastFour)
            {
                lbx.Items.Add(last);
            }
            lbx.Items.Add("===================");
        }

        private void btnToList_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            //string[] presidents = { "Ahmed", "Rami", "Gamal", "Haikel", "Meriem", "Lamya" };
            //List<string> names = presidents.ToList();
            //lbx.Items.Clear();
            //foreach (string name in names)
            //    lbx.Items.Add(name);

            //////////////Exemple 2//////////////
            var numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            List<int> timesTen = numbers.ToList();
            lbx.Items.Clear();
            foreach (int num in timesTen)
            {
                lbx.Items.Add(num);
            }
            lblCount.Text = timesTen.Count.ToString();
        }

        private void btnLet_Click(object sender, EventArgs e)
        {
            Int32[] ArrayA = { 2, 5, 7, 9 };
            Int32[] ArrayB = { 6, 4, 3, 8 };

            var Squares = from QueryA in ArrayA
                                  from QueryB in ArrayB
                                  let TheSquare = QueryA * QueryB
                                  where TheSquare > 30
                                  select new { QueryA, QueryB, TheSquare };

            lbx.Items.Clear();
            foreach (var ThisSquare in Squares)
            {
                lbx.Items.Add(ThisSquare.QueryA.ToString() + " * " +
                   ThisSquare.QueryB.ToString() + " = " +
                   ThisSquare.TheSquare.ToString());
                lbx.Items.Add("====================");
            }
        }

        private void btnRange_Click(object sender, EventArgs e)
        {
            var collection_1 = Enumerable.Range(0, 10);
            var collection_2 = Enumerable.Range(0, 10).Reverse();
            lbx.Items.Clear();
            foreach (var element in collection_1)
            {
                lbx.Items.Add(element);
            }
            lbx.Items.Add("====================");
            foreach (var element in collection_2)
            {
                lbx.Items.Add(element);
            }
            lblCount.Text = "Coll 1 : " + collection_1.Count().ToString() + " && Coll 2 : " + collection_2.Count().ToString();
        }

        private void btnOfType_Click(object sender, EventArgs e)
        {
            object[] numbers = { null, 1.8, false, "two", 3, 4.0f, 5, true, "sept", 7.64, "master", 5.0 };

            ////Query
            //var doubles = from d in numbers.OfType<double>()
            //              select d;
            //var strings = from s in numbers.OfType<string>()
            //              select s;
            //var floats = from f in numbers.OfType<float>()
            //             select f;
            //var integers = from i in numbers.OfType<int>()
            //               select i;
            //var bools = from b in numbers.OfType<bool>()
            //            select b;
            //var objects = from o in numbers.OfType<object>()
            //              select o;

            ////Method
            var doubles = numbers.OfType<double>();
            var strings = numbers.OfType<string>();
            var floats = numbers.OfType<float>();
            var integers = numbers.OfType<int>();
            var bools = numbers.OfType<bool>();
            var objects = numbers.OfType<object>();

            lbx.Items.Clear();
            lbx.Items.Add("Numbers Stored As Doubles = ");
            foreach (var d in doubles)
            {
                lbx.Items.Add(d);
            }
            lbx.Items.Add("====================");
            lbx.Items.Add("Numbers Stored As Strings = ");
            foreach (var s in strings)
            {
                lbx.Items.Add(s);
            }
            lbx.Items.Add("====================");
            lbx.Items.Add("Numbers Stored As Floats = ");
            foreach (var f in floats)
            {
                lbx.Items.Add(f);
            }
            lbx.Items.Add("====================");
            lbx.Items.Add("Numbers Stored As Integers = ");
            foreach (var i in integers)
            {
                lbx.Items.Add(i);
            }
            lbx.Items.Add("====================");
            lbx.Items.Add("Numbers Stored As Bools = ");
            foreach (var b in bools)
            {
                lbx.Items.Add(b);
            }
            lbx.Items.Add("====================");
            lbx.Items.Add("Numbers Stored As Objects = ");
            foreach (var o in objects)
            {
                lbx.Items.Add(o);
            }
        }

        private void btnSkipWhile_Click(object sender, EventArgs e)
        {
            string[] presidents = { "Ahmed", "Ala", "Majdi", "Yassine",  "Meriem", "Gamal", "Rami", "Ritej" };
            IEnumerable<string> items = presidents.SkipWhile(s => s.Length < 6);
            //First items that are less than 6 characters long are not displayed

            List<int> ints = new List<int> { 3, 2, 4, 8, 4, 7, 5, 9 };
            IEnumerable<int> result = ints.SkipWhile(theInt => theInt != 4);
            //The first items whose value is not 4 will not be displayed

            lbx.Items.Clear();
            foreach (string kk in items)
            {
                lbx.Items.Add(kk);
            }
            lbx.Items.Add("================");
            foreach (int kk in result)
            {
                lbx.Items.Add(kk);
            }
        }

        private void btnCompound_Click(object sender, EventArgs e)
        {
            int[] numbersA = { 0, 2, 4, 6, 9 };
            int[] numbersB = { 1, 3, 5, 8 };

            var pairs = from A in numbersA
                        from B in numbersB
                        where A < B
                        select new { A,B };

            lbx.Items.Clear();
            lbx.Items.Add("Pairs Where A < B");
            foreach (var pair in pairs)
            {
                lbx.Items.Add(pair.A +" ; "+ pair.B);
            }
        }

        private void btnTake_Click(object sender, EventArgs e)
        {
            int[] numbers = { 10, 9, 2, 8, 7, 4, 3, 1, 6 };
            IEnumerable<int> lastItems = numbers.Take(7);     // { 10, 9, 2, 8, 7, 4, 3 }
            //Fetch All Items Not Exceeding The 4 Items
            lbx.Items.Clear();
            foreach (var last in lastItems)
            {
                lbx.Items.Add(last);
            }
        }

        private void btnRestriction_Click(object sender, EventArgs e)
        {
            // Restriction Operators : Use Where Clause With Int Array Element
            int[] numbers = { 5, 4, 1, 8, 14, 16, 6, 2, 10, 7, 11, 13, 17, 12, 15, 18, 20, 19, 3, 9 };

            var Nums = numbers.Where(n => n % 4 == 0);

            lbx.Items.Clear();
            lbx.Items.Add("Numbers Divisible By 4");
            foreach (var x in Nums)
            {
                lbx.Items.Add(x);
            }
        }

        private void btnProjection_Click(object sender, EventArgs e)
        {
            //Projection Operators : Do Calculation In Select Statement

            //////////////Exemple 1//////////////
            //int[] numbers = { 5, 4, 1, 3, 9 };
            //var numsPlusOne = from n in numbers
            //                  select n + 1;

            //////////////Exemple 2//////////////
            List<string> words = new List<string>() { "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten" };
            var query = from word in words
                        select word.Substring(0, 2);

            lbx.Items.Clear();

            //lbx.Items.Add("Numbers = ");
            //foreach (var i in numbers)
            //{
            //    lbx.Items.Add(i);
            //}
            //lbx.Items.Add("Numbers + 1 = ");
            //foreach (var i in numsPlusOne)
            //{
            //    lbx.Items.Add(i);
            //}

            foreach (var kk in query)
            {
                lbx.Items.Add(kk);
            }
        }

        private void btnConcat_Click(object sender, EventArgs e)
        {
            string[] names1 = { "Ala", "Ahmed", "Amr", "Ritej", "Raed", "Gamal", "Mahdi" };
            string[] names2 = { "Hassine", "Ehab", "Ala", "Hayet", "Mohamed", "Yasser" };

            var ConcatNames = (from emp1 in names1
                                                select emp1)
                                            .Concat
                                            (from emp2 in names2
                                                select emp2);

            lbx.Items.Clear();
            foreach (var x in ConcatNames)
            {
                lbx.Items.Add(x);
            }
            lblCount.Text = ConcatNames.Count().ToString();
        }

        private void btnAnonymous_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            Func<string, string> strName_1 = delegate (string txt)
            {
                return txt + " LinQ C#"; //Return String
            };

            //////////////Exemple 2//////////////
            Func<string, int> strName_2 = delegate (string txt)
            {
                return txt.Length; //Return Number
            };

            lbx.Items.Clear();
            lbx.Items.Add(strName_1("Hello"));
            lbx.Items.Add("Embedded System = " + strName_2("Embedded System"));
        }

        private void btnToDictionary_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            //Customer c1 = new Customer() { ID = 100, Name = "Ala", Salary = 1500 };
            //Customer c2 = new Customer() { ID = 200, Name = "Hamza", Salary = 2500 };
            //Customer c3 = new Customer() { ID = 300, Name = "Mahdi", Salary = 3500 };
            //Dictionary<int, Customer> mydictionary = new Dictionary<int, Customer>();
            //mydictionary.Add(c1.ID, c1);
            //mydictionary.Add(c2.ID, c2);
            //mydictionary.Add(c3.ID, c3);
            //lbx.Items.Clear();
            //lbx.Items.Add("Total Items : " + mydictionary.Count(key => key.Value.Salary < 3000));

            //////////////Exemple 2//////////////
            //List<Customer> Customers = new List<Customer>()
            //{
            //    new Customer() { ID = 100, Name = "Ala", Salary = 1500 },
            //    new Customer() { ID = 200, Name = "Hamza", Salary = 2500 },
            //    new Customer() { ID = 300, Name = "Mahdi", Salary = 3500 },
            //    new Customer() { ID = 400, Name = "Ritej", Salary = 4500 }
            //};
            //Dictionary<int, Customer> cust = Customers.ToDictionary(s => s.ID);

            //lbx.Items.Clear();
            //foreach (KeyValuePair<int, Customer> kvp in cust)
            //{
            //    lbx.Items.Add(kvp.Key + " ; " + kvp.Value.Name + " ; " + kvp.Value.Salary);
            //    lbx.Items.Add("=====================");
            //}

            //////////////Exemple 3//////////////
            List<Customer> Customers = new List<Customer>()
            {
                new Customer() { ID = 100, Name = "Ala", Salary = 1500 },
                new Customer() { ID = 200, Name = "Hamza", Salary = 2500 },
                new Customer() { ID = 300, Name = "Mahdi", Salary = 3500 },
                new Customer() { ID = 400, Name = "Ritej", Salary = 4500 }
            };

            Dictionary<int, string> cust = Customers.ToDictionary(s => s.ID, s => s.Name);
            lbx.Items.Clear();
            foreach (KeyValuePair<int, string> kvp in cust)
            {
                lbx.Items.Add(kvp.Key + " ; " + kvp.Value);
                lbx.Items.Add("=====================");
            }
        }

        private void btnSequenceEqual_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            int[] strNum1 = { 101, 49, 17, 1080, 2700, 21 };
            int[] strNum2 = { 101, 49, 17, 1080, 2700, 21 };

            //////////////Exemple 2//////////////
            string[] strName1 = { "ala", "amr", "ahmed" };
            string[] strName2 = { "ala", "amr", "ahmed" };

            //////////////Exemple 3//////////////
            float[] strFloat1 = { 5.04f, 1.2f, 9.99f };
            float[] strFloat2 = { 5.040f, 1.2001f, 9.99f };

            //////////////Exemple 4//////////////
            object[] strObjects1 = { null, 1.8f, false, "linq", 3, 4.0f, 5.77, true, "Ala", 7.64, "master", 5.0 };
            object[] strObjects2 = { null, 1.8f, false, "linq", 3, 4.0f, 5.77, true, "Ala", 7.64, "master", 5.0 };

            bool num = strNum1.SequenceEqual(strNum2);
            bool name = strName1.SequenceEqual(strName2);
            bool floatt = strFloat1.SequenceEqual(strFloat2);
            bool obj = strObjects1.SequenceEqual(strObjects2);

            lbx.Items.Clear();
            lbx.Items.Add(num);
            lbx.Items.Add("======================");
            lbx.Items.Add(name);
            lbx.Items.Add("======================");
            lbx.Items.Add(floatt);
            lbx.Items.Add("======================");
            lbx.Items.Add(obj);
        }

        private void btnAggregate_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            var query = numbers.Aggregate((a, b) => a * b);
            lbx.Items.Clear();
            lbx.Items.Add(query);

            //////////////Exemple 2//////////////
            string[] Names = { "Ala", "Hassine", "Mohamed" };
            lbx.Items.Add("==================");
            lbx.Items.Add(Names.Aggregate<string, string, int>
                ("My Name Is ", (a, b) => a + " " + b, a => a.Length));

            //////////////Exemple 3//////////////
            String[] Numbers =
            {
                "One" , "Two" , "Three" ,
                "Four" ,"Five" , "Six", "Seven"
            };
            var ThisQuery = Numbers.Aggregate((ThisElement, Next) => ThisElement + Next);
            lbx.Items.Add("==================");
            lbx.Items.Add(ThisQuery);

            //////////////Exemple 4//////////////
            Int32[] Nums = { 1, 2, 3, 4, 5 };
            var num = Nums.Aggregate((ThisElement, Next) => ThisElement + Next);
            lbx.Items.Add("==================");
            lbx.Items.Add(num.ToString());

            //////////////Exemple 4//////////////
            string strtxt = "Language Integrated Query";
            string[] words = strtxt.Split(' ');
            string strReversed = words.Aggregate((workingSentence, next) =>
                                                  next + " " + workingSentence);
            lbx.Items.Add("==================");
            lbx.Items.Add(strReversed);
        }

        private void btnTakeWhile_Click(object sender, EventArgs e)
        {
            //Display Items Less Than 7 Characters In Length
            IList<string> str = new List<string>() { "Ant", "Arding", "Arrison", "Hayes", "Hoover", "Ackson" };
            var items = str.TakeWhile(x => x.Length < 7);

            //Display numbers less than 7
            int[] numbers = { 5, 4, 1, 3, 2, 6, 9, 8, 6, 7, 2, 0 };
            var Nums = numbers.TakeWhile(n => n < 7);

            lbx.Items.Clear();
            lbx.Items.Add("Display Items Less Than 7");
            foreach (var kk in items)
            {
                lbx.Items.Add(kk);
            }
            lbx.Items.Add("======================");
            lbx.Items.Add("Display Numbers Less Than 7");
            foreach (var kk in Nums)
            {
                lbx.Items.Add(kk);
            }
        }

        private void btnInterExcept_Click(object sender, EventArgs e)
        {
            int[] num1 = { 11, 44, 55, 77, 88, 99 };
            int[] num2 = { 10, 44, 77, 66, 11, 55 };

            var inter = num1.Intersect(num2);

            var ex1 = num1.Except(num2);

            var ex2 = num2.Except(num1);

            lbx.Items.Clear();
            lbx.Items.Add("== Intersection Num1 & Num2 ==");
            foreach (var x in inter)
            {
                lbx.Items.Add(x);
            }
            lbx.Items.Add("== Except Num1 For Num2 ==");
            foreach (var x in ex1)
            {
                lbx.Items.Add(x);
            }
            lbx.Items.Add("== Except Num2 For Num1 ==");
            foreach (var x in ex2)
            {
                lbx.Items.Add(x);
            }
        }

        static double Square(double n)
        {
            return Math.Pow(n, 2);
        }

        private void btnDeferredQuery_Click(object sender, EventArgs e)
        {
            int[] numbers = { 1, 2, 3 };
            var query = from n in numbers select Square(n);
            lbx.Items.Clear();
            foreach (var n in query)
                lbx.Items.Add(n);
        }

        private void btnDefaultIfEmpty_Click(object sender, EventArgs e)
        {
            //////////////Exemple 1//////////////
            string[] presidents = { "Ala", "Ahmed", "Amr", "Ritej", "Raed", "Gamal", "Mahdi" };
            var name = presidents.Where(n => n.Equals("Rami")).DefaultIfEmpty("Mohamed").First();
            lbx.Items.Clear();
            lbx.Items.Add(name);
            lbx.Items.Add("====================");

            //////////////Exemple 2//////////////
            List<string> myList = new List<string> { "Ala", "Ahmed", "Amr", "Ritej", "Raed", "Gamal", "Mahdi" };
            var names = myList.DefaultIfEmpty("List Is Empty");
            foreach (var n in names)
                lbx.Items.Add(n);
            lbx.Items.Add("====================");

            //////////////Exemple 3//////////////
            List<int> numbers = new List<int>() { };
            IEnumerable<int> result = numbers.DefaultIfEmpty();
            foreach (int num in result)
            {
                lbx.Items.Add(num);
            }

        }
    }
}
