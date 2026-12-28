public class Solution {
    public int MaxArea(int[] height) {
        
        int left=0, right=height.Length-1;
        int maxVolume=0;
        while(left<right){
            int volume = Volume(left,right,height[left], height[right]);
            if(volume>maxVolume)
                maxVolume=volume;
            if(height[left]<height[right])
                left++;
            else
                right--;
        }
        return maxVolume;


    }
    private int Volume(int left, int right, int leftHeight, int rightHeight){
        int width= right-left;
        int height= Math.Min(leftHeight, rightHeight);
        return  width* height;
    }
}