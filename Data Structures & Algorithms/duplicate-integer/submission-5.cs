public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> appearances = new HashSet<int>();

        foreach (int n in nums) {
            if (!appearances.Add(n)) {
                return true;
            }
        }

        return false;
    }
}
