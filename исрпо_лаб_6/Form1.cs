using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace исрпо_лаб_6
{
    public partial class Form1 : Form
    {
        // ================= МОДЕЛИ ДАННЫХ =================
        BindingList<Group> groups = new BindingList<Group>();
        BindingList<Student> students = new BindingList<Student>();
        BindingList<Subject> subjects = new BindingList<Subject>();
        BindingList<Mark> marks = new BindingList<Mark>();

        // Ссылки на элементы
        TabControl tabControl;
        DataGridView dgvGroups, dgvStudents, dgvSubjects, dgvMarks;
        Button btnAddGroup, btnDeleteGroup;
        Button btnAddStudent, btnDeleteStudent;
        Button btnAddSubject, btnDeleteSubject;
        Button btnAddMark, btnDeleteMark;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dataGridView1;
        private TabPage tabPage2;
        private DataGridView dataGridView2;
        private TabPage tabPage3;
        private DataGridView dataGridView3;
        private TabPage tabPage4;
        private DataGridView dataGridView4;
        private Button button1;
        private Button button2;

        public Form1()
        {
            // Настраиваем саму форму
            this.Text = "ИС Деканат - Управление базой данных";
            this.Size = new Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 248, 255); // Нежно-голубой фон формы (AliceBlue)

            SetupControls();    // Создаем интерфейс
            SetupDataGrids();   // Привязываем данные и настраиваем заголовки
            LoadInitialData();  // Заполняем тестовыми данными
        }

        // ================= ДИНАМИЧЕСКОЕ СОЗДАНИЕ ИНТЕРФЕЙСА =================
        private void SetupControls()
        {
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(tabControl);

            // --- Вкладка 1: Группы (ГОЛУБОЙ) ---
            TabPage tabGroups = new TabPage("Группы");
            tabGroups.BackColor = Color.LightBlue;
            dgvGroups = CreateGrid();
            btnAddGroup = CreateButton("Добавить", 10, 420, Color.DeepSkyBlue);
            btnDeleteGroup = CreateButton("Удалить", 120, 420, Color.DeepSkyBlue);

            btnAddGroup.Click += btnAddGroup_Click;
            btnDeleteGroup.Click += btnDeleteGroup_Click;

            tabGroups.Controls.Add(dgvGroups);
            tabGroups.Controls.Add(btnAddGroup);
            tabGroups.Controls.Add(btnDeleteGroup);
            tabControl.TabPages.Add(tabGroups);

            // --- Вкладка 2: Студенты (СИНИЙ) ---
            TabPage tabStudents = new TabPage("Студенты");
            tabStudents.BackColor = Color.CornflowerBlue;
            dgvStudents = CreateGrid();
            btnAddStudent = CreateButton("Добавить", 10, 420, Color.RoyalBlue);
            btnDeleteStudent = CreateButton("Удалить", 120, 420, Color.RoyalBlue);

            btnAddStudent.Click += btnAddStudent_Click;
            btnDeleteStudent.Click += btnDeleteStudent_Click;

            tabStudents.Controls.Add(dgvStudents);
            tabStudents.Controls.Add(btnAddStudent);
            tabStudents.Controls.Add(btnDeleteStudent);
            tabControl.TabPages.Add(tabStudents);

            // --- Вкладка 3: Дисциплины (РОЗОВЫЙ) ---
            TabPage tabSubjects = new TabPage("Дисциплины");
            tabSubjects.BackColor = Color.LightPink;
            dgvSubjects = CreateGrid();
            btnAddSubject = CreateButton("Добавить", 10, 420, Color.HotPink);
            btnDeleteSubject = CreateButton("Удалить", 120, 420, Color.HotPink);

            btnAddSubject.Click += btnAddSubject_Click;
            btnDeleteSubject.Click += btnDeleteSubject_Click;

            tabSubjects.Controls.Add(dgvSubjects);
            tabSubjects.Controls.Add(btnAddSubject);
            tabSubjects.Controls.Add(btnDeleteSubject);
            tabControl.TabPages.Add(tabSubjects);

            // --- Вкладка 4: Успеваемость (ФИОЛЕТОВЫЙ) ---
            TabPage tabMarks = new TabPage("Успеваемость");
            tabMarks.BackColor = Color.MediumPurple;
            dgvMarks = CreateGrid();
            btnAddMark = CreateButton("Добавить", 10, 420, Color.DarkViolet);
            btnDeleteMark = CreateButton("Удалить", 120, 420, Color.DarkViolet);

            btnAddMark.Click += btnAddMark_Click;
            btnDeleteMark.Click += btnDeleteMark_Click;

            tabMarks.Controls.Add(dgvMarks);
            tabMarks.Controls.Add(btnAddMark);
            tabMarks.Controls.Add(btnDeleteMark);
            tabControl.TabPages.Add(tabMarks);

            // Остальные цвета (сиреневый, пурпурный, бирюзовый) можно использовать 
            // для других элементов, если добавишь вкладки, либо для кнопок.
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(800, 390),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,

                // ====== ИЗМЕНЕНИЯ ДЛЯ ЗАГОЛОВКОВ ======
                // 1. Делаем шапку таблицы выше (в пикселях)
                ColumnHeadersHeight = 50,
                // 2. Запрещаем пользователю случайно менять эту высоту мышкой (чтобы не сломать верстку)
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                // 3. Включаем перенос текста на новую строку, если он не влезает по ширине
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True,
                    Alignment = DataGridViewContentAlignment.MiddleCenter, // Выравниваем текст по центру
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)         // Делаем шрифт заголовков жирным
                }
            };
        }

        // Перегрузка метода для создания кнопок с указанием цвета
        private Button CreateButton(string text, int x, int y, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = backColor,
                ForeColor = Color.White, // Белый текст
                FlatStyle = FlatStyle.Flat // Убирает объемные рамки кнопки
            };
        }

        // ================= ПРИВЯЗКА И ЗАГОЛОВКИ =================
        private void SetupDataGrids()
        {
            dgvGroups.DataSource = groups;
            dgvStudents.DataSource = students;
            dgvSubjects.DataSource = subjects;
            dgvMarks.DataSource = marks;

            // Меняем названия столбцов на русские
            dgvGroups.Columns["Id"].HeaderText = "Код группы";
            dgvGroups.Columns["Name"].HeaderText = "Название группы";
            dgvGroups.Columns["Course"].HeaderText = "Курс";

            dgvStudents.Columns["Id"].HeaderText = "Код студента";
            dgvStudents.Columns["FullName"].HeaderText = "ФИО";
            dgvStudents.Columns["GroupId"].HeaderText = "Код группы";
            dgvStudents.Columns["BirthDate"].HeaderText = "Дата рождения";

            dgvSubjects.Columns["Id"].HeaderText = "Код дисциплины";
            dgvSubjects.Columns["Name"].HeaderText = "Название дисциплины";
            dgvSubjects.Columns["Teacher"].HeaderText = "Преподаватель";

            dgvMarks.Columns["Id"].HeaderText = "Код оценки";
            dgvMarks.Columns["StudentId"].HeaderText = "Код студента";
            dgvMarks.Columns["SubjectId"].HeaderText = "Код дисциплины";
            dgvMarks.Columns["Grade"].HeaderText = "Оценка";
        }

        // ================= ТЕСТОВЫЕ ДАННЫЕ (ПО 6 ЗАПИСЕЙ) =================
        private void LoadInitialData()
        {
            // 1. Группы (6 штук)
            groups.Add(new Group { Id = 1, Name = "ПИ-21", Course = 2 });
            groups.Add(new Group { Id = 2, Name = "ИС-22", Course = 1 });
            groups.Add(new Group { Id = 3, Name = "БД-20", Course = 3 });
            groups.Add(new Group { Id = 4, Name = "ПИ-23", Course = 1 });
            groups.Add(new Group { Id = 5, Name = "ИС-21", Course = 2 });
            groups.Add(new Group { Id = 6, Name = "ПРОГ-19", Course = 4 });

            // 2. Студенты (6 штук)
            students.Add(new Student { Id = 1, FullName = "Иванов Иван Иванович", GroupId = 1, BirthDate = new DateTime(2004, 5, 12) });
            students.Add(new Student { Id = 2, FullName = "Петрова Анна Сергеевна", GroupId = 2, BirthDate = new DateTime(2005, 3, 8) });
            students.Add(new Student { Id = 3, FullName = "Сидоров Алексей Петрович", GroupId = 1, BirthDate = new DateTime(2004, 11, 23) });
            students.Add(new Student { Id = 4, FullName = "Смирнова Ольга Игоревна", GroupId = 3, BirthDate = new DateTime(2003, 7, 15) });
            students.Add(new Student { Id = 5, FullName = "Кузнецов Дмитрий Олегович", GroupId = 4, BirthDate = new DateTime(2005, 2, 1) });
            students.Add(new Student { Id = 6, FullName = "Козлова Екатерина Андреевна", GroupId = 5, BirthDate = new DateTime(2004, 9, 30) });

            // 3. Дисциплины (6 штук)
            subjects.Add(new Subject { Id = 1, Name = "Базы данных", Teacher = "Сидоров А.А." });
            subjects.Add(new Subject { Id = 2, Name = "Программирование", Teacher = "Кузнецов Б.Б." });
            subjects.Add(new Subject { Id = 3, Name = "Высшая математика", Teacher = "Иванова Е.В." });
            subjects.Add(new Subject { Id = 4, Name = "Физика", Teacher = "Смирнов П.П." });
            subjects.Add(new Subject { Id = 5, Name = "История", Teacher = "Волкова Н.В." });
            subjects.Add(new Subject { Id = 6, Name = "Английский язык", Teacher = "Петров А.С." });

            // 4. Успеваемость (6 штук)
            marks.Add(new Mark { Id = 1, StudentId = 1, SubjectId = 1, Grade = 5 });
            marks.Add(new Mark { Id = 2, StudentId = 2, SubjectId = 2, Grade = 4 });
            marks.Add(new Mark { Id = 3, StudentId = 3, SubjectId = 1, Grade = 3 });
            marks.Add(new Mark { Id = 4, StudentId = 1, SubjectId = 2, Grade = 5 });
            marks.Add(new Mark { Id = 5, StudentId = 4, SubjectId = 3, Grade = 4 });
            marks.Add(new Mark { Id = 6, StudentId = 5, SubjectId = 1, Grade = 5 });
        }

        // ================= ОБРАБОТЧИКИ КНОПОК =================
        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            groups.Add(new Group { Id = groups.Count + 1, Name = "Новая группа", Course = 1 });
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(24, 23);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(569, 295);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(561, 266);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(561, 266);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(7, 7);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(548, 253);
            this.dataGridView1.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dataGridView3);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(561, 266);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dataGridView4);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(561, 266);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(6, 6);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(549, 254);
            this.dataGridView2.TabIndex = 0;
            // 
            // dataGridView3
            // 
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(6, 6);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(549, 254);
            this.dataGridView3.TabIndex = 0;
            // 
            // dataGridView4
            // 
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Location = new System.Drawing.Point(6, 6);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(549, 254);
            this.dataGridView4.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(28, 325);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 36);
            this.button1.TabIndex = 1;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(176, 326);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(124, 36);
            this.button2.TabIndex = 2;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(605, 373);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            this.ResumeLayout(false);

        }

        private void btnDeleteGroup_Click(object sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow != null)
                groups.RemoveAt(dgvGroups.CurrentRow.Index);
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            students.Add(new Student { Id = students.Count + 1, FullName = "Новый студент", GroupId = 1, BirthDate = DateTime.Now });
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
                students.RemoveAt(dgvStudents.CurrentRow.Index);
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            subjects.Add(new Subject { Id = subjects.Count + 1, Name = "Новая дисциплина", Teacher = "Преподаватель" });
        }

        private void btnDeleteSubject_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow != null)
                subjects.RemoveAt(dgvSubjects.CurrentRow.Index);
        }

        private void btnAddMark_Click(object sender, EventArgs e)
        {
            marks.Add(new Mark { Id = marks.Count + 1, StudentId = 1, SubjectId = 1, Grade = 5 });
        }

        private void btnDeleteMark_Click(object sender, EventArgs e)
        {
            if (dgvMarks.CurrentRow != null)
                marks.RemoveAt(dgvMarks.CurrentRow.Index);
        }
    }

    // ================= КЛАССЫ ДАННЫХ =================
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Course { get; set; }
    }

    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int GroupId { get; set; }
        public DateTime BirthDate { get; set; }
    }

    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Teacher { get; set; }
    }

    public class Mark
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int Grade { get; set; }
    }
}