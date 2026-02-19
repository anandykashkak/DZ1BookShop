using System;
namespace BookShop
{
    public class Book//класс book шаблон для создания объектов книга
    {
        //cвойства книги поля доступные для чтения и записи
        public int Id { get; set; }//уникальный номер книги
        public string Title { get; set; }//название
        public string Author { get; set; }//автор
        public string Genre { get; set; }//жанр
        public bool HasDiscount { get; set; }//есть ли скидка true да false нет
    }
}