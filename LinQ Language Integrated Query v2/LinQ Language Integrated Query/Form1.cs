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
                new Employee() {Number=01,Name="Ala",City="Tunisie",Salary=1500,Sons=new string[] { "Amr","Elyes","Majdi", "Karim" } },
                new Employee() {Number=02,Name="Ahmed",City="Algérie",Salary=2500, Sons=new string[] { "Hayet","Maha"} },
                new Employee() {Number=03,Name="Marwen",City="Maroc",Salary=3500  },
                new Employee() {Number=04,Name="Imen",City="Iraq",Salary=4500 ,Sons=new string[] { "Haikel","Gamal","Amine","Mazen","Rayen"}},
                new Employee() {Number=05,Name="Raed",City="Qatar",Salary=5500 },
                new Employee() {Number=06,Name="Mariem",City="Iraq",Salary=6500,Sons=new string[] { "Kamal","Adel","Salem"}  },
                new Employee() {Number=07,Name="Ritej",City="Tunisie",Salary=7500 },
                new Employee() {Number=08,Name="Walid",City="Iraq",Salary=8500 ,Sons=new string[] { "Ritej","Raed","Islem", "Ehab" } },
                new Employee() {Number=09,Name="Achref",City="Tunisie",Salary=9500 },
                new Employee() {Number=10,Name="Said",City="Algérie",Salary=6600 ,Sons=new string[] { "Sami","Rami","Mounir"} },
                new Employee() {Number=11,Name="Wael",City="Iraq",Salary=1500 },
                new Employee() {Number=12,Name="Yasser",City="Maroc",Salary=3500,Sons=new string[] { "Adam"}  },
                new Employee() {Number=13,Name="Lamya",City="Algérie",Salary=5500 }
            };

        Employee[] employees_2 =
            {
                new Employee() {Number=01,Name="Ala",City="Tunisie",Salary=1500,Sons=new string[] { "Amr","Elyes","Majdi", "Amine" } },
                new Employee() {Number=02,Name="Tohami",City="Algérie",Salary=2500, Sons=new string[] { "Hayet","Maha","Ehab","Ibtissem", "Asmaa" } },
                new Employee() {Number=03,Name="Aizdine",City="Maroc",Salary=3500,Sons=new string[] { "Haikel","Gamal"}  },
                new Employee() {Number=04,Name="Haider",City="Iraq",Salary=4500 }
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

        private void btnZip_Click(object sender, EventArgs e)
        {

            int[] Num_Sequence = { 10, 20, 30, 40, 50 };
            string[] Words_Sequence = { "Ten", "Twenty", "Thirty", "Fourty","Fifty" };

            var Res_Sequence = Num_Sequence.Zip(Words_Sequence, (One, Two) => One + " : " + Two);

            lbx.Items.Clear();

            foreach (var item in Res_Sequence)
                lbx.Items.Add(item);

        }

        private void btnUnionQueryMeth_Click(object sender, EventArgs e)
        {
            // Union 2 Class
            var all = employees_1.Union(employees_2);

            lbx.Items.Clear();
            foreach (var x in all)
            {
                lbx.Items.Add(x.Number + " ; " + x.Name + " ; " + x.City + " ; " + x.Salary + " ; Sons : " + x.Sons.Count());
            }

        }

        private void btnQueryDTintoDT_Click(object sender, EventArgs e)
        {

            DataTable tblEmp = new DataTable("myEmp");
            tblEmp.Columns.Add("Number", typeof(int)); // Index 0
            tblEmp.Columns.Add("Name"); // Index 1
            tblEmp.Columns.Add("City"); // Index 2
            tblEmp.Columns.Add("Salary", typeof(int)); // Index 3

            tblEmp.Rows.Add(111, "Mouad", "Nabeul", 6500);
            tblEmp.Rows.Add(222, "Zaki", "Tunis", 4500);
            tblEmp.Rows.Add(333, "Yassin", "Sousse", 6500);
            tblEmp.Rows.Add(444, "Hamza", "Sfax", 1200);
            tblEmp.Rows.Add(555, "Idriss", "Gafsa", 3200);
            tblEmp.Rows.Add(666, "Karima", "Jendouba", 4700);
            tblEmp.Rows.Add(777, "Fatima", "Sfax", 9500);
            tblEmp.Rows.Add(888, "Mohsin", "Tunis", 3200);
            tblEmp.Rows.Add(999, "Ala", "Nabeul", 4200);
            tblEmp.Rows.Add(100, "Ahmed", "Tunis", 3650);
            tblEmp.Rows.Add(101, "Raed", "Sousse", 6320);
            tblEmp.Rows.Add(102, "Hayet", "Sfax", 1750);
            tblEmp.Rows.Add(103, "Mohamed", "Gafsa", 8400);
            tblEmp.Rows.Add(104, "Ritej", "Jendouba", 6420);
            tblEmp.Rows.Add(105, "Maha", "Sfax", 3100);
            tblEmp.Rows.Add(106, "Amine", "Tunis", 8710);
            tblEmp.Rows.Add(107, "Aziz", "Nabeul", 3050);
            tblEmp.Rows.Add(108, "Hatheim", "Mahdia", 9600);
            tblEmp.Rows.Add(109, "Maysa", "Sousse", 1400);

            var res = from emp in tblEmp.AsEnumerable()
                      where emp[2].ToString().Contains("s")
                      select emp;

            DataTable dt = res.CopyToDataTable();

            DataGridView dgv = new DataGridView();
            Controls.Add(dgv);
            dgv.Height = Height;
            dgv.Width += 175;
            lbx.Visible = false;

            dgv.DataSource = dt;

        }

        private void btnFirstOrDefault_Click(object sender, EventArgs e)
        {

            string[] name = { "Ala", "Yassin", "Majdi", "Ritej", "Raed", "Iheb" };

            // string[] name = { }; // Array Is Empty ( Return True )

            var FirstName_1 = name.FirstOrDefault(a => a.StartsWith("A")); // Return False
            var FirstName_2 = name.FirstOrDefault(a => a.StartsWith("S")); // Return True

            lbx.Items.Clear();
            lbx.Items.Add(FirstName_1 == null);
            lbx.Items.Add(FirstName_2 == null);

        }

        private void btnReverse_Click(object sender, EventArgs e)
        {
            //Example 1 : Char
            char[] myWord = { 'L', 'I', 'N', 'Q' };

            lbx.Items.Clear();

            lbx.Items.Add("=== Example 1 : Char ===");

            lbx.Items.Add("Word Is = ");
            foreach (char arr in myWord)
                lbx.Items.Add(arr);

            IQueryable<char> RevChar = myWord.AsQueryable().Reverse();

            lbx.Items.Add("Reversed Word Is = ");
            foreach (char c in RevChar)
                lbx.Items.Add(c);

            //Example 1 : String
            string[] strWord = { "EMBEDDED SYSTEM" };

            lbx.Items.Add("=== Example 2 : Word ===");

            lbx.Items.Add("Word Is = ");
            foreach (string arr in strWord)
                lbx.Items.Add(arr);

            var resultstring = strWord.Reverse().Select(c => new string(c.Reverse().ToArray())).ToArray();

            lbx.Items.Add("Reversed Word Is = ");
            foreach (string c in resultstring)
                lbx.Items.Add(c);

        }

        private void btnRepeat_Click(object sender, EventArgs e)
        {

            lbx.Items.Clear();

            IEnumerable<string> RepStrings = Enumerable.Repeat("EMBEDDED SYSTEM : LINQ C#", 15); // Repeat Phrase 15 Times

            foreach (String myStr in RepStrings)
                lbx.Items.Add(myStr);

        }

        private void btnToLookup_Click(object sender, EventArgs e)
        {

            // Example 1
            //List<Customer> myCus = new List<Customer>()
            //{
            //  new Customer() { ID = 5, Name = "Ala" , Salary = 2100 },
            //  new Customer() { ID = 6, Name = "Aymen",  Salary = 1800 },
            //  new Customer() { ID = 7, Name = "Rami",Salary = 1000  },
            //  new Customer() { ID = 8, Name = "Ritej",Salary = 2100  },
            //  new Customer() { ID = 1, Name = "Raed", Salary = 1700 },
            //  new Customer() { ID = 2, Name = "Seif",  Salary = 2200 },
            //  new Customer() { ID = 3, Name = "Majdi",  Salary = 2500 },
            //  new Customer() { ID = 4, Name = "Iheb" , Salary = 1400 },
            //  new Customer() { ID = 9, Name = "Meriem",Salary = 1900  },
            //  };

            //var mySal = myCus.ToLookup(x => x.Salary).ToList();

            //lbx.Items.Clear();

            //foreach (var group in mySal)

            //{
            //    lbx.Items.Add("==== Number : " + group.Key + " ====");

            //    foreach (var item in group)
            //        lbx.Items.Add(item.Salary);
            //}

            // Example 2
            List<Book> mybook = new List<Book>()
            {
                new Book(){ Id=1,Title="C# Language",Author="Ala"},
                new Book(){ Id=7,Title="Java Language",Author="Amr"},
                new Book(){ Id=4,Title="Kotlin Language",Author="Iheb"},
                new Book(){ Id=4,Title="VB Language",Author="Mohamed"},
                new Book(){ Id=5,Title="HTML Language",Author="Yasser"},
                new Book(){ Id=8,Title="JS Language",Author="Yassin"},
                new Book(){ Id=7,Title="Python Language",Author="Majdi"},
                new Book(){ Id=8,Title="WinDev Language",Author="Said"},
                new Book(){ Id=3,Title="C++ Language",Author="Walid"},
                new Book(){ Id=10,Title="SQL Language",Author="Mourad"}
            };

            //mybook.ToLookup() method is used to print the value of the data in the pair/collection of items.  

            var Emp = mybook.ToLookup(x => x.Title);
            lbx.Items.Add(">>> Grouping Books by Title >>>");
            lbx.Items.Add("======================");

            foreach (var myKey in Emp)
            {
                lbx.Items.Add(" * " + myKey.Key);

                // Lookup Books by Title  
                foreach (var item in Emp[myKey.Key])
                {
                    lbx.Items.Add("      " + item.Id + "\t" + item.Title + "\t" + item.Author);
                }
            }
        }

        private void btnLastOrDefault_Click(object sender, EventArgs e)
        {

            string[] name = { "ala", "haikel", "mohamed", "ritej", "saddam", "oussama" };

            // string[] name = {  }; // Sequence Is Empty ( Return True )

            var FirstName_1 = name.LastOrDefault(a => a.StartsWith("k")); // Return True
            var FirstName_2 = name.LastOrDefault(a => a.StartsWith("o")); // Return True

            lbx.Items.Clear();
            lbx.Items.Add(FirstName_1 == null);
            lbx.Items.Add(FirstName_2 == null);

        }

        private void btnFirst_Click(object sender, EventArgs e)
        {

            //string[] name = { "Ala", "Yassin", "Majdi", "Ritej", "Raed", "Iheb" };

            string[] name = {  };

            //var FirstName_1 = name.First(); // Returns the first item by default (Ala)
            //var FirstName_2 = name.First(a => a.StartsWith("A")); // Returns the element that begins with the letter "A" (Ala)
            //var FirstName_3 = name.First(a => a.StartsWith("M")); // Returns the element that begins with the letter "M" (Majdi)
            //var FirstName_4 = name.First(a => a.StartsWith("X")); // Returns the element that begins with the letter "X" (Error)

            var FirstName_5 = name.FirstOrDefault(); // Returns the first item by default (Ala) // True
            var FirstName_6 = name.FirstOrDefault(a => a.StartsWith("A")); // Returns the element that begins with the letter "A" (Ala) // True
            var FirstName_7 = name.FirstOrDefault(a => a.StartsWith("M")); // Returns the element that begins with the letter "M" (Majdi) // True
            var FirstName_8 = name.FirstOrDefault(a => a.StartsWith("X")); // Returns the element that begins with the letter "X" (True)

            lbx.Items.Clear();

            //lbx.Items.Add(FirstName_1);
            //lbx.Items.Add(FirstName_2);
            //lbx.Items.Add(FirstName_3);
            //lbx.Items.Add(FirstName_4);

            lbx.Items.Add("==========");

            lbx.Items.Add(FirstName_5 == null);
            lbx.Items.Add(FirstName_6 == null);
            lbx.Items.Add(FirstName_7 == null);
            lbx.Items.Add(FirstName_8 == null);

        }

        private void btnLast_Click(object sender, EventArgs e)
        {

            string[] name = { "Ala", "Haikel", "Mohamed", "Ritej", "Saddem", "Oussama", "Ahmed" };

            //string[] name = { };

            //var FirstName_1 = name.Last(); // Returns the last item by default (Ahmed)
            //var FirstName_2 = name.Last(a => a.StartsWith("A")); // Returns the last element that begins with the letter "A" (Ahmed)
            //var FirstName_3 = name.Last(a => a.StartsWith("M")); // Returns the last element that begins with the letter "M" (Mohamed)
            //var FirstName_4 = name.Last(a => a.StartsWith("X")); // Returns the last element that begins with the letter "X" (Error)

            var FirstName_5 = name.LastOrDefault(); // Returns the last item by default (Ahmed)
            var FirstName_6 = name.LastOrDefault(a => a.StartsWith("A")); // Returns the element that begins with the letter "A" (Ahmed)
            var FirstName_7 = name.LastOrDefault(a => a.StartsWith("M")); // Returns the element that begins with the letter "M" (Mohamed)
            var FirstName_8 = name.LastOrDefault(a => a.StartsWith("X")); // Returns the element that begins with the letter "X" (True)

            lbx.Items.Clear();

            //lbx.Items.Add(FirstName_1);
            //lbx.Items.Add(FirstName_2);
            //lbx.Items.Add(FirstName_3);
            //lbx.Items.Add(FirstName_4);

            lbx.Items.Add("==========");

            lbx.Items.Add(FirstName_5 == null);
            lbx.Items.Add(FirstName_6 == null);
            lbx.Items.Add(FirstName_7 == null);
            lbx.Items.Add(FirstName_8 == null);

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {

            var all_1 = employees_1.Select(emps => emps);

            var all_2 = employees_1.Select(emps => new { emps.Number, emps.Name,emps.City });

            lbx.Items.Clear();

            foreach (var x in all_1)
                lbx.Items.Add(x.Number + " ; " + x.Name + " ; " + x.City);

            lbx.Items.Add("============");

            foreach (var x in all_2)
                lbx.Items.Add(x.Number + " ; " + x.Name + " ; " + x.City);

        }

        private void btnSelectMany_Click(object sender, EventArgs e)
        {

            var res_1 = employees_1.Select(emps => emps.Sons); // Incorrect
            var res_2 = employees_1.SelectMany(emps => emps.Sons); // Correct

            lbx.Items.Clear();

            foreach (var x in res_1)
                lbx.Items.Add(x);

           lbx.Items.Add("=========");

            foreach (var x in res_2)
                lbx.Items.Add(x);

        }

        private void btnThenBy_Click(object sender, EventArgs e)
        {

            Book[] books =
           {
                new Book(){ Id=1,Title="C# Language",Author="Ala"},
                new Book(){ Id=7,Title="Java Language",Author="Amr"},
                new Book(){ Id=4,Title="Kotlin Language",Author="Iheb"},
                new Book(){ Id=4,Title="VB Language",Author="Mohamed"},
                new Book(){ Id=5,Title="HTML Language",Author="Yasser"},
                new Book(){ Id=8,Title="JS Language",Author="Yassin"},
                new Book(){ Id=7,Title="Python Language",Author="Majdi"},
                new Book(){ Id=8,Title="WinDev Language",Author="Said"},
                new Book(){ Id=3,Title="C++ Language",Author="Walid"},
                new Book(){ Id=10,Title="SQL Language",Author="Mourad"},
            };

            //Arrange Data By More Than One Element

            var all = from item in books
                      orderby item.Id, item.Title
                      select item;

            var list_1 = books.OrderBy(item => item.Id).ThenByDescending(item => item.Title);
            var list_2 = books.OrderBy(item => item.Id).ThenBy(item => item.Title);

            lbx.Items.Clear();

            foreach (var x in list_1)
            {
                lbx.Items.Add(x.Id + " ; " + x.Title + " ; " + x.Author);

            }

            lbx.Items.Add("=============");

            foreach (var m in list_2)
            {
                lbx.Items.Add(m.Id + " ; " + m.Title + " ; " + m.Author);
            }

        }

        private void btnElementAt_Click(object sender, EventArgs e)
        {

            string[] name = { "Ala", "Ahmed", "Mohamed", "Ritej", "Raed", "Haikel" };
            //string[] name = { };

            var FirstName = name.ElementAt(4); // Index (0 ==> 5)

            lbx.Items.Clear();
            lbx.Items.Add(FirstName);

        }

        private void btnSingle_Click(object sender, EventArgs e)
        {

            try
            {
                string[] name = { "Mohamed", "Ritej" };

                var strName = name.Single(); // Error (Sequence have more elements)

                lbx.Items.Clear();
                lbx.Items.Add(strName == null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

}

        private void btnSingleOrDefault_Click(object sender, EventArgs e)
        {

            try
            {

                string[] name_1 = { }; // Empty Array
                string[] name_2 = { "Ahmed" };
                string[] name_3 = { "Ahmed", "Haikel" };

                var strName_1 = name_1.SingleOrDefault(); // True
                var strName_2 = name_2.SingleOrDefault(); // False
                //var strName_3 = name_3.SingleOrDefault(); // Error

                lbx.Items.Clear();
                lbx.Items.Add(strName_1 == null);
                lbx.Items.Add(strName_2 == null);
                //lbx.Items.Add(strName_3 == null);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnArrayUnion_Click(object sender, EventArgs e)
        {

            // Union 2 Array
            string[] names1 = { "Ala", "Yasser", "Mohamed", "Ritej", "Raed", "Haikel" };
            string[] names2 = { "Raed", "Ihab", "Ala", "Hayet", "Amr", "Yasser", "Saddem" };

            var all = names2.Union(names1);

            lbx.Items.Clear();

            foreach (var x in all)
                lbx.Items.Add(x);

        }

        private void btnElementAtOrDefault_Click(object sender, EventArgs e)
        {

            //Example 1
            string[] name = { "imen", "ahmed", "amr", "ritej", "raed", "haikel" };
            var FirstName = name.ElementAtOrDefault(5); // Index (0 ==> 5) 
            lbx.Items.Clear();
            lbx.Items.Add(FirstName); // Return haikel
            lbx.Items.Add(FirstName == null); // Return False

            //Example 2
            //int[] numbers = { }; // Return 0
            //var query = numbers.ElementAtOrDefault(4);
            //lbx.Items.Clear();
            //lbx.Items.Add(query);

        }
    }
}
