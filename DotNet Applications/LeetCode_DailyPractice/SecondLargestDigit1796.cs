public class Solution {
    public int SecondHighest(string s) {
        int largest = -1, second = -1;

        for(int i=0;i<s.Length; i++){
            int d=-1;
            if(char.IsDigit(s[i])){
                     d = s[i]-'0';
            }
            if(d>largest){
                second = largest;
                largest = d;
                
            }
            else if(d<largest && d>second)
                second =d;

        }
        return second;
    }
}