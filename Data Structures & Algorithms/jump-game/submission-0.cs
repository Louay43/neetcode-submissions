public class Solution {
    public bool CanJump(int[] nums) {
        int farthest = 0;

        for (int index = 0; index < nums.Length; index++) {
            if (index > farthest) {
                return false;
            }

            farthest = System.Math.Max(farthest, index + nums[index]);
            if (farthest >= nums.Length - 1) {
                return true;
            }
        }

        return false;
    }
}
