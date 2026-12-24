public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        int n = temperatures.Length;
        int[] daysCount = new int[n];
        Stack<int> indicesStack = new Stack<int>();

        for(int i = 0; i < n; i++){
            while(indicesStack.Count > 0 &&  temperatures[i] > temperatures[indicesStack.Peek()]){
                int previousDayIndex = indicesStack.Pop();
                daysCount[previousDayIndex] = i - previousDayIndex;
            }

            indicesStack.Push(i);
        }

        return daysCount;
    }
}
