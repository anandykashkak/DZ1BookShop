using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
namespace BookShop
{
    public partial class Form1 : Form
    {
        //списки для хранения данных в памяти программы
        private List<Book> books = new List<Book>();//все книги
        private List<string> authors = new List<string>();//все авторы
        private List<string> genres = new List<string>();//все жанры
        public Form1()//конструктор выполняется при запуске программы
        {
            InitializeComponent(); //создаёт все элементы на форме таблицу кнопки меню
            LoadData();//загружаем данные из файлов
            FillComboBoxes();//заполняем выпадающие списки
            RefreshDataGridView();//показываем книги в таблице
        }
        private void LoadData()//загрузка данныз из файлов
        {
            //загрузка авторов из файла Authors.txt
            if (File.Exists("Authors.txt"))//проверяем есть ли файл
            {
                string[] lines = File.ReadAllLines("Authors.txt");//читаем все строки
                foreach (string line in lines)
                {
                    int spaceIndex = line.IndexOf(' ');//ищем позицию первого пробела чтобы отделить номер от имени
                    if (spaceIndex > 0)
                    {
                        string authorName = line.Substring(spaceIndex + 1).Trim();//берём часть строки после пробела это имя автора
                        authors.Add(authorName);
                    }
                    else
                    {
                        authors.Add(line);//если пробела нет странный формат добавляем строку целиком
                    }
                }
            }
            else
            {
                MessageBox.Show("Файл Authors.txt не найден!");
            }
            if (File.Exists("Genres.txt"))//загрузка жанров из файла Genres.txt
            {
                string[] lines = File.ReadAllLines("Genres.txt");
                foreach (string line in lines)
                {
                    int spaceIndex = line.IndexOf(' ');
                    if (spaceIndex > 0)
                    {
                        string genreName = line.Substring(spaceIndex + 1).Trim();
                        genres.Add(genreName);
                    }
                    else
                    {
                        genres.Add(line);
                    }
                }
            }
            else
            {
                MessageBox.Show("Файл Genres.txt не найден!");
            }
            if (File.Exists("Books.txt"))//загрузка книг из файла Books.txt
            {
                string[] lines = File.ReadAllLines("Books.txt");
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');//разделяем строку по запятой
                    if (parts.Length == 4)//должно быть 4 части
                    {
                        string firstPart = parts[0].Trim();
                        int dotIndex = firstPart.IndexOf('.'); 
                        if (dotIndex > 0)
                        {
                            string idStr = firstPart.Substring(0, dotIndex);//номер книги часть до точки
                            int id = Convert.ToInt32(idStr);//преобразуем в число
                            string title = firstPart.Substring(dotIndex + 1).Trim();//название часть после точки и пробела
                            string authorNumStr = parts[1].Trim();//номер автора вторая часть преобразуем в число
                            int authorNumber = Convert.ToInt32(authorNumStr);
                            string genreNumStr = parts[2].Trim();//номер жанра третья часть
                            int genreNumber = Convert.ToInt32(genreNumStr);
                            string discountStr = parts[3].Trim();//наличие скидки четвёртая часть сравниваем со словом true
                            bool hasDiscount = (discountStr == "true");
                            if (authorNumber >= 1 && authorNumber <= authors.Count && genreNumber >= 1 && genreNumber <= genres.Count)//проверяем что номера автора и жанра не выходят за границы списков
                            {
                                string author = authors[authorNumber - 1];//получаем имя автора и жанра по индексу номера начинаются с 1
                                string genre = genres[genreNumber - 1];
                                Book book = new Book();//создаём объект книги и добавляем в список
                                book.Id = id;
                                book.Title = title;
                                book.Author = author;
                                book.Genre = genre;
                                book.HasDiscount = hasDiscount;
                                books.Add(book);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Файл Books.txt не найден!");
            }
        }
        private void FillComboBoxes()//заполнение выпадающих списков combobox
        {
            comboBoxFilterAuthor.Items.Clear();//для фильтра по автору
            comboBoxFilterAuthor.Items.Add("Все");//добавляем пункт Все
            foreach (string author in authors)
            {
                comboBoxFilterAuthor.Items.Add(author);
            }
            comboBoxFilterAuthor.SelectedIndex = 0;//выбираем Все по умолчанию
            comboBoxFilterGenre.Items.Clear();//для фильтра по жанру
            comboBoxFilterGenre.Items.Add("Все");
            foreach (string genre in genres)
            {
                comboBoxFilterGenre.Items.Add(genre);
            }
            comboBoxFilterGenre.SelectedIndex = 0;
            comboBoxAuthor.Items.Clear();//для выбора автора при добавлении/редактировании
            foreach (string author in authors)
            {
                comboBoxAuthor.Items.Add(author);
            }
            comboBoxGenre.Items.Clear();//для выбора жанра при добавлении/редактировании
            foreach (string genre in genres)
            {
                comboBoxGenre.Items.Add(genre);
            }
        }
        private void RefreshDataGridView()//обновление таблицы датагридвю с учётом фильтров
        {
            List<Book> filteredBooks = new List<Book>();//создаём временный список для отфильтрованных книг
            string selectedAuthor = null;//определяем какой автор выбран в фильтре
            if (comboBoxFilterAuthor.SelectedItem != null)
                selectedAuthor = comboBoxFilterAuthor.SelectedItem.ToString();
            string selectedGenre = null;//определяем какой жанр выбран в фильтре
            if (comboBoxFilterGenre.SelectedItem != null)
                selectedGenre = comboBoxFilterGenre.SelectedItem.ToString();
            foreach (Book book in books)//проходим по всем книгам и выбираем те которые подходят под фильтры
            {
                bool authorMatches = (selectedAuthor == "Все") || (book.Author == selectedAuthor);//проверка по автору если выбран Все или автор совпадает
                bool genreMatches = (selectedGenre == "Все") || (book.Genre == selectedGenre);//проверка по жанру если выбран Все или жанр совпадает
                if (authorMatches && genreMatches)
                {
                    filteredBooks.Add(book);
                }
            }
            dataGridViewBooks.DataSource = null;//привязываем отфильтрованный список к таблице
            dataGridViewBooks.DataSource = filteredBooks;
            if (dataGridViewBooks.Columns["Id"] != null)// Настраиваем заголовки столбцов
            {
                dataGridViewBooks.Columns["Id"].HeaderText = "№";
                dataGridViewBooks.Columns["Id"].Width = 40;
            }
            if (dataGridViewBooks.Columns["Title"] != null)
                dataGridViewBooks.Columns["Title"].HeaderText = "Название";
            if (dataGridViewBooks.Columns["Author"] != null)
                dataGridViewBooks.Columns["Author"].HeaderText = "Автор";
            if (dataGridViewBooks.Columns["Genre"] != null)
                dataGridViewBooks.Columns["Genre"].HeaderText = "Жанр";
            if (dataGridViewBooks.Columns["HasDiscount"] != null)
                dataGridViewBooks.Columns["HasDiscount"].HeaderText = "Скидка";
        }
        private void dataGridViewBooks_SelectionChanged(object sender, EventArgs e)//выбор строки в таблице
        {
            if (dataGridViewBooks.SelectedRows.Count > 0)//если выбрана хотя бы одна строка
            {
                Book selectedBook = dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;//получаем выбранную книгу из строки таблицы
                if (selectedBook != null)
                {
                    textBoxTitle.Text = selectedBook.Title;//отображаем её данные в полях внизу
                    comboBoxAuthor.SelectedItem = selectedBook.Author;
                    comboBoxGenre.SelectedItem = selectedBook.Genre;
                    if (selectedBook.HasDiscount)
                        radioButtonDiscountYes.Checked = true;
                    else
                        radioButtonDiscountNo.Checked = true;
                }
            }
        }
        private void comboBoxFilterAuthor_SelectedIndexChanged(object sender, EventArgs e)//изменение фильтра по автору
        {
            RefreshDataGridView();//перерисовываем таблицу с новым фильтром
        }
        private void comboBoxFilterGenre_SelectedIndexChanged(object sender, EventArgs e)//изменение фильта по жанру
        {
            RefreshDataGridView();
        }
        private void buttonResetFilter_Click(object sender, EventArgs e)//кнопка сбросить фильтр
        {
            comboBoxFilterAuthor.SelectedIndex = 0;//Выбираем Все
            comboBoxFilterGenre.SelectedIndex = 0;
        }
        private void добавитьКнигуToolStripMenuItem_Click(object sender, EventArgs e)//добавить книгу
        {
            BookEditForm form = new BookEditForm(authors, genres);//создаём форму для добавления книги передаём списки авторов и жанров
            if (form.ShowDialog() == DialogResult.OK)//показываем форму как диалог ждём, пока её закроют
            {
                int newId;//определяем новый id для книги
                if (books.Count == 0)
                    newId = 1;//если книг нет начинаем с 1
                else
                {
                    int maxId = 0;//ищем максимальный id среди существующих книг
                    foreach (Book b in books)
                    {
                        if (b.Id > maxId)
                            maxId = b.Id;
                    }
                    newId = maxId + 1;
                }
                form.Book.Id = newId;//устанавливаем id
                books.Add(form.Book);//добавляем книгу в список
                RefreshDataGridView();//обновляем таблицу
            }
        }
        private void редактироватьКнигуToolStripMenuItem_Click(object sender, EventArgs e)//редактировать книгу
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)//проверяем выбрана ли книга
            {
                MessageBox.Show("Сначала выберите книгу в таблице");
                return;
            }
            Book selectedBook = dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;//получаем выбранную книгу
            BookEditForm form = new BookEditForm(authors, genres);//создаём форму редактирования
            form.SetBook(selectedBook);//передаём книгу в форму
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshDataGridView();//обновляем таблицу
            }
        }
        private void удалитьКнигуToolStripMenuItem_Click(object sender, EventArgs e)//удалить книгу
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выберите книгу в таблице");
                return;
            }
            Book selectedBook = dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;
            DialogResult result = MessageBox.Show($"Удалить книгу \"{selectedBook.Title}\"?","Подтверждение",MessageBoxButtons.YesNo);// Спрашиваем подтверждение
            if (result == DialogResult.Yes)
            {
                books.Remove(selectedBook);//удаляем из списка
                RefreshDataGridView();//обновляем таблицу
                textBoxTitle.Text = "";//очищаем поля деталей
                comboBoxAuthor.SelectedIndex = -1;
                comboBoxGenre.SelectedIndex = -1;
                radioButtonDiscountNo.Checked = true;
            }
        }
    }
}