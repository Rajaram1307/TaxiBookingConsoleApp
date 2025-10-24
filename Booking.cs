using System;
using System.Collections;
class Booking{
    public int CustomerId{
        get;
        set;
    }
    public int PickUp{
        get;
        set;
    }
    public int Drop{
        get;
        set;
    }
    public int Time{
        set;
        get;
    }
    public int TaxiId{
        get;
        set;
    }
        
    public Booking(int customerId,int pickUp,int drop,int time){
        CustomerId = customerId;
        PickUp = pickUp;
        Drop = drop;
        Time = time;
    }
    public void displayCustomer(){
           Console.WriteLine($"CustumerId: {CustomerId} | Taxi id: {TaxiId} PickUp Place: {PickUp} | Drop Place: {Drop} | PickUp time: {Time}:00");
    }
    public int calculateFare(){
        int d = Math.Abs(Drop - PickUp) * 15;
        int fare = 100 + (d - 5) * 10;
        return fare;
    }
} 