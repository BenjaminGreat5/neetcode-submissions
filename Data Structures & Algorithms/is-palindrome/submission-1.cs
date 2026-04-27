public class Solution {
    public bool IsPalindrome(string s) {
        int start = 0;
        int last = s.Length - 1;
        while(start < last)
        {
            if (!char.IsLetterOrDigit(s[start]))
            {
                start++;
                continue;
            }
            if (!char.IsLetterOrDigit(s[last]))
            {
                last--;
                continue;
            }
            if (char.ToLower(s[start]) != char.ToLower(s[last]))
            {
                return false;
            }
            start += 1;
            last -= 1;        
        }
        return true;
    }
}
