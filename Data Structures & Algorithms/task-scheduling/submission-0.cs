public class Solution {

    /*
        given a set of cpu instructions represented by letters

        uppercase must ignore everything else

        each cycle iteration compeleted

        any instruction that is the same must be seperated by n cpu cycles

        n times through tasks arr

        we only accept valid instructions into the queue

        and then we iterate the count each time an instruction removed and 
        entered int a queue to represent one cycle when and instruction

        appears we add it into the queue but its priority will be represented

        by n everything else would have a priority of 1
    
    // [ X X Y Y]

    [X,X]
    c:
    public int LeastInterval(char[] tasks, int n) {
        var q = new PriorityQueue<char,int>();
        var count = 0;
        iterate through the array

        foreach(var task in tasks){
       }     

        return count;
    }


        solution 2:

        create count bucket

        add all the instructions of tasks by looping 

        then after add each by getting the asci characters to get the numbers

        iterate through the count bucket add the the prio queue

        and then use a FIFO queue structure to handle cooldown with a time
        field running as the global time for the task scheduler


        then keeping track of the remaining time, and time ready at for the FIFO 
        queue to remove an element add it baack in the prio queue then remove 

        the final time is what we need to represent the CPU cycles

    }        
        
    */
    public int LeastInterval(char[] tasks, int n) {
        var pq = new PriorityQueue<int,int>();
        var q  = new Queue<(int remainingTime, int readyAt)>();
        var timer = 0;
        int[] count = new int[26];

        foreach(var task in tasks){
            count[task - 'A']++;
        }

        for(int i = 0; i < 26;i++){
            if(count[i] > 0) pq.Enqueue(count[i],-count[i]);
        }

        while(q.Count > 0 || pq.Count > 0){
           timer++;
            while(q.Count > 0 && q.Peek().readyAt <= timer){
                var ready =  q.Dequeue();
                pq.Enqueue(ready.remainingTime,-ready.remainingTime);
            }  
           if(pq.Count > 0){
            var remaining = pq.Dequeue();
          
            var nextRemaining = remaining - 1;
            if(nextRemaining > 0){
            q.Enqueue((nextRemaining,timer + n + 1));
            }
           } 
        }
        return timer;
    }
}
