using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using RegexSearch.Core.Models;

namespace RegexSearch.Core.Services
{
    public class SearchService
    {
        // Режим 1: Поиск через регулярное выражение
        public List<MatchResult> SearchRegex(string text)
        {
            var results = new List<MatchResult>();
            // Regex для варианта 24: 2 буквы, 2 цифры, 16 букв/цифр
            var regex = new Regex(@"\b[A-Z]{2}\d{2}[A-Z0-9]{16}\b");
            var matches = regex.Matches(text);
            int count = 1;

            foreach (Match m in matches)
            {
                results.Add(new MatchResult
                {
                    Number = count++,
                    Value = m.Value,
                    Position = m.Index,
                    Length = m.Length
                });
            }
            return results;
        }

        // Режим 2: Поиск через конечный автомат
        public List<MatchResult> SearchAutomaton(string text)
        {
            var results = new List<MatchResult>();
            State state = State.Start;
            int startIdx = 0;
            int count = 1;
            int alnumCount = 0; // Счетчик для 16 символов

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                bool isLatUpper = c >= 'A' && c <= 'Z';
                bool isDigit = c >= '0' && c <= '9';
                bool isLatAlnum = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');

                switch (state)
                {
                    case State.Start:
                        if (isLatUpper) { state = State.Letter1; startIdx = i; alnumCount = 0; }
                        break;
                    case State.Letter1:
                        if (isLatUpper) state = State.Letter2;
                        else { state = State.Start; i = startIdx; }
                        break;
                    case State.Letter2:
                        if (isDigit) state = State.Digit1;
                        else { state = State.Start; i = startIdx; }
                        break;
                    case State.Digit1:
                        if (isDigit) state = State.Digit2;
                        else { state = State.Start; i = startIdx; }
                        break;
                    case State.Digit2:
                        if (isLatAlnum) { state = State.Alphanums; alnumCount = 1; }
                        else { state = State.Start; i = startIdx; }
                        break;
                    case State.Alphanums:
                        if (isLatAlnum)
                        {
                            alnumCount++;
                            if (alnumCount == 16) state = State.Accept;
                        }
                        else { state = State.Start; i = startIdx; }
                        break;
                }

                if (state == State.Accept)
                {
                    results.Add(new MatchResult
                    {
                        Number = count++,
                        Value = text.Substring(startIdx, 20),
                        Position = startIdx,
                        Length = 20
                    });
                    state = State.Start; // Сброс для поиска следующих совпадений
                    alnumCount = 0;
                }
            }
            return results;
        }
    }
}