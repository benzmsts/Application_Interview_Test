using System;
using System.Linq;
using WebApplication.Services.Abstract;

namespace WebApplication.Services.Concrete
{
    public class StringService: IStringService
    {
        public bool IsPalindrome(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return true;
            var new_string = new string(
                value
                    .Where(char.IsLetterOrDigit)
                    .Select(char.ToLower)
                    .ToArray()
            );
            var left = 0;
            var right = new_string.Length - 1;
            while (left < right)
            {
                if (new_string[left] != new_string[right])
                    return false;

                left++;
                right--;
            }
            return true;
        }

        public string ReverseWords(string value)
        {
            if (string.IsNullOrWhiteSpace(value))return string.Empty;
            var words = value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Array.Reverse(words);
            return string.Join(" ", words);
        }
    }
}
