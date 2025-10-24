using System;
using System.Collections.Generic;
class Taxi{
    public int TaxiId{
        get;
        set;
    }
    public bool IsAvailable{
        get;
        set;
    }
    public int CurrentLoc{
        get;
        set;
    }
    public int TotalEarings{
        get;
        set;
    }
    public List<string> Trips{
        get;
        set;
    }
    public Taxi(int id){
        TaxiId = id;
        IsAvailable = true;
        CurrentLoc = 1;
        TotalEarings = 0;
        Trips = new List<string>();
    }


}