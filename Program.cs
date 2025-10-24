using System;
using System.Collections.Generic;
using System.Collections;
class Program{
    static List<Taxi> taxis = new List<Taxi>();
    static List<Booking> bookings = new List<Booking>();
    static void Main(string [] args){
       for(int i = 1;i <= 4;i++){
        taxis.Add(new Taxi(i));
       }
        Console.WriteLine("\t\t Call taxi booking");
        Console.WriteLine("\t\t -----------------");
       bool isExit = true;
       while(isExit){
        Console.WriteLine("\t\t1. Book Taxi");
        Console.WriteLine("\t\t2. Display Taxi Details");
        Console.WriteLine("\t\t3. Display  Customers Details");
        Console.WriteLine("\t\t4. Exit");
        Console.WriteLine("\t\t ----------------------");
        Console.WriteLine("\t\t Enter the one choice :");
        Console.WriteLine("\t\t ----------------------");
        int choice = Convert.ToInt32(Console.ReadLine());
        switch(choice){
            case 1:
               Console.WriteLine("\t\t------------------------------------");
               Console.WriteLine("\t\tFill the option to book your tickets");
               Console.WriteLine("\t\t------------------------------------");
                book();
                break;
            case 2:
                display();
                break;
            case 3:
                DiisplayCus();
                break;
            case 4:
                isExit = false;
                Console.WriteLine("Thanks for coming");
                break;
            default:
                Console.WriteLine("Invaild Choice");
                break;            
        }
       }

    }
    
     public static void book(){
        Console.WriteLine($"Enter your Adhaar id");
        int id = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the pickup Point from 1 - 5");
        int pickUp = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Drop Point from 1 - 5");
        int drop = Convert.ToInt32(Console.ReadLine());
        if(pickUp >= 5 && drop >= 5){
            Console.WriteLine("\t\tSorry current service not available for this Location..");
            return;
        }
        Console.WriteLine("Enter the pickup Time");
        int time = Convert.ToInt32(Console.ReadLine());
        if(time >= 25){
            Console.WriteLine("\t\tInvalid time format..");
            return;
        }
        Booking booking = new Booking(id,pickUp,drop,time);
        Taxi selectedTaxi = findAvaiable(time);
        if(selectedTaxi == null){
             Console.WriteLine("\t\tSorry currently no taxi available......(-_-)");
             return ;
        }
        booking.TaxiId = selectedTaxi.TaxiId;
        int fare = booking.calculateFare();
        selectedTaxi.TotalEarings += fare;
        selectedTaxi.CurrentLoc = drop;
        selectedTaxi.IsAvailable = false;
        selectedTaxi.Trips.Add($"{id}--{drop}--{pickUp}--{fare}");
        bookings.Add(booking);
        Console.WriteLine($"\t\t --------------------------------------");
        Console.WriteLine($"\t\tTotal amount for your travel Rs {fare}");
        Console.WriteLine($"\t\tSuccessfully Booked....               ");
        Console.WriteLine($"\t\t --------------------------------------");
        
   }
   public static Taxi findAvaiable(int time){
         foreach(Taxi t in taxis){
            if(t.IsAvailable){
                return t;
            }
         }
         foreach(Taxi t in taxis){
         Booking lastBooking = null;
                foreach(Booking b in bookings){
                    if(b.TaxiId == t.TaxiId){
                        if(lastBooking == null || b.Time > lastBooking.Time){
                            lastBooking = b;
                        }
                    }
                }
                if(lastBooking != null  && lastBooking.Time < time){
                    t.IsAvailable = true;
                    return t;
                }
         }
         return null;
   }
  public static void display(){
    Console.WriteLine("\t\t\t Details of Taxis");
    Console.WriteLine("\t\t\t ================");
    foreach(Taxi t in taxis){
        Console.WriteLine($"Taxi id : {t.TaxiId} \t||\t Current location {t.CurrentLoc} \t||\t total earning {t.TotalEarings}");
    }
    Console.WriteLine("\t\t\t ================");
  }
  public static void DiisplayCus(){
    Console.WriteLine("\t\t\t===================");
    Console.WriteLine("\t\t\tDetails of customer");
    Console.WriteLine("\t\t\t-------------------");
    foreach(var b in bookings){
        b.displayCustomer();
    }
     Console.WriteLine("\t\t\t===================");
  }
  
}
