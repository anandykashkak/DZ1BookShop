using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace BookShop
{
    public partial class BookEditForm : Form
    {
        public Book Book { get; set; }//здесь будет храниться книга которую мы добавляем или редактируем
        private List<string> authors;//списки авторов и жанров которые нам передаёт главная форма
        private List<string> genres;
        public BookEditForm(List<string> authors, List<string> genres)//конструктор вызывается при создании формы
        {
            InitializeComponent();//эта команда создаёт все элементы на форме кнопки поля
            this.authors = authors;//сохраняем полученные списки во внутренние переменные
            this.genres = genres;
            foreach (string author in authors)//заполняем выпадающие списки сombobox авторами и жанрами
            {
                comboBoxAuthor.Items.Add(author);
            }
            foreach (string genre in genres)
            {
                comboBoxGenre.Items.Add(genre);
            }
        }
        public void SetBook(Book book)//этот метод вызывается когда мы редактируем существующую книгу
        {
            Book = book;//сохраняем книгу которую будем редактировать
            textBoxTitle.Text = book.Title;//заполняем поля на форме данными из книги
            comboBoxAuthor.SelectedItem = book.Author;
            comboBoxGenre.SelectedItem = book.Genre;
            if (book.HasDiscount)//устанавливаем переключатель скидки
                radioButtonYes.Checked = true;//если скидка есть выбираем есть
            else
                radioButtonNo.Checked = true;//иначе выбираем нет
        }
        private void buttonSave_Click(object sender, EventArgs e)//нажатие на кнопку cохранить
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text))//проверяем заполнены ли все поля
            {
                MessageBox.Show("Введите название книги");
                return;
            }
            if (comboBoxAuthor.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }
            if (comboBoxGenre.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр");
                return;
            }
            if (Book == null)//если мы добавляли новую книгу то создаём пустой объект
                Book = new Book();
            Book.Title = textBoxTitle.Text;//записываем данные из полей формы в объект book
            Book.Author = comboBoxAuthor.SelectedItem.ToString();
            Book.Genre = comboBoxGenre.SelectedItem.ToString();
            Book.HasDiscount = radioButtonYes.Checked; //true если выбран есть иначе false
            DialogResult = DialogResult.OK;//сообщаем главной форме что нажали ok
            Close();//закрываем форму
        }
        private void buttonCancel_Click(object sender, EventArgs e)//нажатие на кнопку отмена
        {
            DialogResult = DialogResult.Cancel;//сообщаем что отменили
            Close();//закрываем форму
        }
    }
}