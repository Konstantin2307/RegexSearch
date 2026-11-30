namespace RegexSearch.Core.Models
{
    public class MatchResult
    {
        public int Number { get; set; } // Порядковый номер совпадения 
        public string Value { get; set; } = string.Empty; // Найденная подстрока 
        public int Position { get; set; } // Позиция начала подстроки в тексте
        public int Length { get; set; } // Длина найденной подстроки 
    }
}