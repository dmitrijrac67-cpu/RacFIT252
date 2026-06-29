namespace task01
{
    public static class StringExtensions
    {
        public static bool IsPalindrome(this string input)
        {
            if (input.Length ==0) return false;

            bool result = true;

            string temp = input.ToLower();
            string temp2 = temp.Replace(" ", "");

            string ResStr = null;
            
            foreach (char ch in temp2)
            {
                if (char.IsLetter(ch)) ResStr += ch;
            }

            for (int i = 0; i < ResStr.Length; i++)
            {
                if (ResStr[i] != ResStr[ResStr.Length - 1 - i])
                {
                    result = false;
                    break;
                }
            }

            return result;
        }
    }
}
