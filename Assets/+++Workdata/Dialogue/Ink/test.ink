=== ChestNPC ===

= Hello1
Hello there! Say, you haven't seen my green alien figurine, have you? Not sure, but I might've put into the <color=\#AA0000>chest over there with the code 1234</color>, but who knows...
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
Oh, but I am sure it must be there...
->END

= GiveItem
OH MY GOODNESS! THANK YOU SO, SO MUCH!!!
~ Event("ItemGiven")
->END

= ItemGiven
I FINALLY HAVE HIM BACK!
->END