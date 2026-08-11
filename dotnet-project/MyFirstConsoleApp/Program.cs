using System;
using System.Collections.Generic;



class Messages
{

    static List<string> message = new List<string>();


    public static string Response;
	

	
	static Messages(){
		
		
		Console.WriteLine("Welcome to the Oreo, type 'open' to see your responses");
		
		
		
            message.Add("Message 1: Joanna");
            message.Add("Message 2: Philipi");
            message.Add("Message 3: Alexandria");
            message.Add("Message 4: Paul");
		
	}
     public static void MessageApp()
    {
		Response = Console.ReadLine();
			Console.WriteLine("Your Messages");


        if (Response == "open")
        {
          


			foreach(string sms in message){
				Console.WriteLine(sms);
			}
        } else
        {
        }
    }

    static void Main()
    {
		while(Response != "open") {
			Console.WriteLine("Type 'open' in order to see messages");
		MessageApp();
		}
	{

		}
	 
    }
	}

