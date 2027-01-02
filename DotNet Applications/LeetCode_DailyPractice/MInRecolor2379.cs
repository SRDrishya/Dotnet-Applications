public class Solution {
    public int MinimumRecolors(string blocks, int k) {

        int whites = 0;
        for (int i = 0; i < k; i++)
            if (blocks[i] == 'W') whites++;
        var minWhites = whites;
        for(int i=k; i<blocks.Length;i++){
            if(blocks[i]=='W')
                whites++;
            if(blocks[i-k]=='W')
                whites--;

            minWhites = Math.Min(minWhites,whites) ;
        }
        return minWhites;

    }
}