public class Solution {
    public int MinMeetingRooms(int[][] intervals) {
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
        var minEndTimes = new PriorityQueue<int, int>();

        foreach (var interv in intervals) {

            if (minEndTimes.Count > 0 && interv[0] >= minEndTimes.Peek()) {
                minEndTimes.Dequeue();
            }
            minEndTimes.Enqueue(interv[1], interv[1]);
        }

        return minEndTimes.Count;
    }
}
