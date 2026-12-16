# ICG_FINAL_EXAM

Ice Reflection:
I was unable to create a cubemap to use to sample the reflection, so instead I decided to manufacture the reflection per-object.
I did this by creating a second version of each object positioned inverted at the bottom of the true object. 
I then created a shader that uses the y position in object space to determine distance from the object that it is reflecting and scaled the alpha value based on that to create a smooth fade out of the reflection.
I then applied a tint the same colour as the ice to this reflection object to add the effect that the reflected image was coming off of the ice.

<img width="625" height="335" alt="image" src="https://github.com/user-attachments/assets/2febb97b-7d17-4e41-91d3-e128fee1ab32" />

Transparency:
I decided to create a transparency effect for the nets on each end of the ice, as you are able to see through the netting partially.
To do this I would ideally have used a net texture to sample for the transparency levels, but as I do not have one I opted to use a noise pattern instead to approximate it.
I then stepped the noise pattern to create holes in it, then input those values into the alpha level of the shader.
To allow for more reusability/customizability I then added a simple editable colour that is applied in the shader.

<img width="499" height="364" alt="image" src="https://github.com/user-attachments/assets/14b5d441-c89f-4f68-9189-1d47dca2c04b" />

For my first additional shader I decided to create a simple "Audience" that moves and has different colours applied to them.
To create this audience I started with a noise texture that I incrementally stepped to create multiple different areas of colour. I then subtracted the smaller of these areas from the larger ones to encourage more colour variety, and to prevent them from overflowing when added together.
I then separately multiplied each resulting pattern from the initial noise by a different colour, customizable in the material, to create the effect of different people wearing different colours.

<img width="751" height="437" alt="image" src="https://github.com/user-attachments/assets/e679bae1-5019-47bd-ae61-c1987cfedead" />

The final result of this is visible in the preview above.

To make this audience feel more alive I then added movement to them using the time value, a sin function, and a customizable direction, speed, and amplitude value. 
I started by getting the world time, multiplying it by the speed, and passing it through a sin function. I did this instead of the built in sin time function to allow the speed to be variable.
After this i multiplied the sin value by the direction, to allow the same shader to be used for both sides of the rink, and the amplitude to be able to adjust the fans' movements.
Finally I split the object position, added the result of these calculations to the x value, and recombined them before passing the result into the vertex position node.

<img width="618" height="320" alt="image" src="https://github.com/user-attachments/assets/027b428b-581f-4441-b4a6-e83582d83d81" />

For the final additional shader I added a tiled texture to the puck to make it appear as if it is spinning. 
To achieve this I used the world position of the object, split it into its components, and added the x and y together. I did this because a puck will only be spinning horizontaly, and not over itself like a ball, but I wanted there to be rotation while it was moving on the y axis.
With the some of those coordinates I then multiplied it by a speed value so the rate of spin on the puck is adjustable, and recombined it into the x position of a vector 2, leaving the y to always be 0 so to not have tumbling or end over end rotation appearing.
I then applied this offset vector 2 to a texture, I used default square tile texture, though a noise/more rough texture would have been a better approximation if I had the time.
This texture was then multiplied with a base colour, to allow for different coloured pucks and colour correction, before being passed to the colour output.

<img width="641" height="246" alt="image" src="https://github.com/user-attachments/assets/113a8d27-4813-4a21-822f-c8cacef9c580" />
