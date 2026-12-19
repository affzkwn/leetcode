class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
        LastWeek();
        Today();

    }

    public static int[] LastWeek()
    {
        return [0, 2, 5, 3, 7, 8 ,4 ];
        throw new NotImplementedException("Please implement the (static) BirdCount.LastWeek() method");
    }

    public int Today()
    {
         return birdsPerDay[^1];
    }

    public void IncrementTodaysCount()
    {
         birdsPerDay[^1]++;
    }

    public bool HasDayWithoutBirds()
    {
        foreach (int number in birdsPerDay)
        {
            if ( number == 0)
            return true;
        }
        return false;
        throw new NotImplementedException("Please implement the BirdCount.HasDayWithoutBirds() method");
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int daysToCount = Math.Min(numberOfDays, birdsPerDay.Length);
        int count = 0;

        for (int i = 0; i < daysToCount; i++)
        {
            count += birdsPerDay[i];
        }
    
        return count;
        throw new NotImplementedException("Please implement the BirdCount.CountForFirstDays() method");
    }

    public int BusyDays()
    {
        int count = 0;

        for (int i = 0; i < birdsPerDay.Length; i++)
        {
            if (birdsPerDay[i] >= 5){
                count ++;
            }
        }
    
        return count;
        throw new NotImplementedException("Please implement the BirdCount.BusyDays() method");
    }
}
