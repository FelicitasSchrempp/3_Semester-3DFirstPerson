=== ChestNPC ===

= Hello1
~ Event("LookAround")
Hello there! Say, you haven't seen my green alien figurine, have you? Not sure, but I might've put into the <color=\#AA0000>chest over there with the code 1234</color>, but who knows...
~ Event("End")
->END

= Hello2
Have you checked <color=\#AA0000>the chest over there with the code 1234</color>?
->END

= RetrievedItem
Oh, you opened the chest. Was my figurine in there?
+ [Give the figurine] -> GiveItem

+ [Keep it] -> NoItem
->END

= NoItem
~ Event("Sad")
Oh, but I am sure it must be there...
~ Event("End")
->END

= GiveItem
~ Event("Excited")
OH MY GOODNESS! THANK YOU SO, SO MUCH!!!
~ Event("ItemGiven")
~ Event("End")
->END

= ItemGiven
~ Event("Happy")
I FINALLY HAVE HIM BACK!
->END