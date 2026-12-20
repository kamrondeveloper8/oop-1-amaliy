class Book
{
    private string name;
    private string author;
    private int price;

    public Book(string name)
    {
        this.name = name;
    }

    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            if (value != "")
            {
                name = value;
            }
            else
            {
                Console.WriteLine("(name) matn kiritilmadi!");
            }
        }
    }

    public string Author
    {
        get
        {
            return author;
        }
        set
        {
            if (value != "")
            {
                author = value;
            }
            else
            {
                Console.WriteLine("(author) matn kiritilmadi!");
            }
        }
    }

    public int Price
    {
        get
        {
            return price;
        }
        set
        {
            if (value >= 0)
            {
                price = value;
            }
            else
            {
                Console.WriteLine("manfiy son kiritmang!");
            }
        }
    }

    public void Info()
    {
        Console.WriteLine($"Kitob nomi: {name}\nKitob muallifi: {author}\nKitob narxi: {price}");
    }
}
class Program
{
    static void Main()
    {
        Book book = new Book("Tush");
        book.Author = "Navoiy";
        book.Price = 12;
        book.Info();
    }
}