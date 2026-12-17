namespace PCBuilder.Models
{
    // ВТОРОЙ файл определения того же класса Component
    // При компиляции объединяется с Component.cs в один класс
    public partial class Component
    {
        public string DisplayInfo =>
            $"{Name} — {Manufacturer}\n{Characteristics}\nЦена: {Price:N0} ₽";

        public string ShortInfo => $"{Name} ({Manufacturer}) — {Price:N0} ₽";
    }
}