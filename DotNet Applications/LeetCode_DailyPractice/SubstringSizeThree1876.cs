public class Solution {
    public int CountGoodSubstrings(string s) {

            var goodStringsCount = 0;
            
            for(int i=0;i<=s.Length-3;i++){
               char a=s[i];
               char b=s[i+1];
               char c=s[i+2];
                if(a!=b && b!=c && c!=a)
                    goodStringsCount++;

            }

        return goodStringsCount;
    }
}