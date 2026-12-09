using System;
namespace AnythingElse
{
    public enum CafeDayPhase { Practice, Serving, BetweenCustomers, Complete }
    public sealed class CafeDay
    {
        public CafeDayPhase Phase { get; private set; }
        public int Goal { get; private set; } = 5;
        public int Served { get; private set; }
        public int Left { get; private set; }
        public int CompletedVisits => Served+Left;
        public bool Running => Phase==CafeDayPhase.Serving || Phase==CafeDayPhase.BetweenCustomers;
        public bool GoalReached => Served>=Goal;
        public float NextArrivalAt { get; private set; }
        public void Start(int goal)
        {
            if(goal<1)throw new ArgumentOutOfRangeException(nameof(goal));
            Goal=goal;Served=Left=0;NextArrivalAt=0;Phase=CafeDayPhase.Serving;
        }
        // One completion per visit, only after physical departure and resolved payment/handoff.
        public bool FinishVisit(float now,bool served,float delay)
        {
            if(Phase!=CafeDayPhase.Serving)return false;
            if(served)Served++;else Left++;
            Phase=GoalReached?CafeDayPhase.Complete:CafeDayPhase.BetweenCustomers;
            NextArrivalAt=now+Math.Max(0,delay);return true;
        }
        public bool Arrive(float now)
        {
            if(Phase!=CafeDayPhase.BetweenCustomers || now<NextArrivalAt)return false;
            Phase=CafeDayPhase.Serving;return true;
        }
        public void End(){if(Running)Phase=CafeDayPhase.Complete;}
        public void Practice(){Phase=CafeDayPhase.Practice;Served=Left=0;NextArrivalAt=0;}
    }
    // Randomized bags give every personality a turn, without immediate repeats across bags.
    public sealed class CustomerQueue
    {
        readonly Random random;
        readonly int[] bag;
        int remaining,last=-1;
        public CustomerQueue(int count,Random random)
        {
            if(count<1)throw new ArgumentOutOfRangeException(nameof(count));
            this.random=random??throw new ArgumentNullException(nameof(random));bag=new int[count];
        }
        public int Next()
        {
            if(remaining==0)
            {
                for(int i=0;i<bag.Length;i++)bag[i]=i;
                for(int i=bag.Length-1;i>0;i--){int j=random.Next(i+1);int value=bag[i];bag[i]=bag[j];bag[j]=value;}
                remaining=bag.Length;
                if(bag.Length>1 && bag[remaining-1]==last)
                {int value=bag[remaining-1];bag[remaining-1]=bag[0];bag[0]=value;}
            }
            last=bag[--remaining];return last;
        }
    }
}
