using System;

class Program
{
    static void Main(string[] args)
    {
        Address WeddingAddress = new Address("505 S", "Provo", "Utah", "United States", "84606");
        Address ICenter = new Address("50 W Viking Dr", "Rexburg", "Idaho", "United States", "83460");
        Address Pinnacle_Beach = new Address("943 Sea  Eagle Loop", "Bodega Bay", "California", "United States", "94923");
        
        Receptions Wedding = new Receptions("Scott's Wedding", "Getting married woohoo", "12/31/2027", "6:00pm", WeddingAddress, "wedding.email@gmail.com");

        Lectures BYUI = new Lectures("Tuesday Devotional", "Listen to a prophet this tuesday", "12/8/26", "11:30am", ICenter, "Jeffrey R. Holland", 2500);
        
        Outdoors Picnic = new Outdoors("Picnic on the Beach", "An evening filled with food and joy", "07/22/2027", "12:00pm", Pinnacle_Beach, "Sunny with a light breeze");

        Wedding.DisplayFull();
        Picnic.DisplayFull();
        BYUI.DisplayFull();

        Wedding.DisplayShort();
        BYUI.DisplayShort();
        Picnic.DisplayShort();

        Wedding.DisplayStandard();
        BYUI.DisplayStandard();
        Picnic.DisplayStandard();
    


    }
}