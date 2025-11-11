# COMP3180 Final Project

Included is a rough timeline below. Fill this in from week to week to show your progress throughout semester.

<details>
  <summary>Markdown formatting tips (Click to expand)</summary>
  Below are a number of tips for adding images and other formatting to your journal. We recommend you give them all a go. You can remove this section from your journal when you are done with it.

  ## Inserting images
  You can (and should!) insert images into your journal. To do so, place the images inside a folder within your repo and insert them using the following template, replacing text in "<>" appropriately:
  ```
  ![<Image description>](<path to image>/<image name and file extension>)
  ```
  For example:
  ```
  ![This is my awesome image!](images/coolimage.png)
  ```
  ## Inserting Quotes
  Quotes can be a useful way to add sections from your readings into your journal for reference later. To add them, place a ">" marker in front of each line (or using `<br>` to seperate them). Example:

  > This is the first line of my awesome quote!<br>And here is another line! How cool!

  No marker here, so the quote is broken. But I can bring it back...
  > Like this!
  ## Inserting Code
  Code snippets can be a good way to place algorithms, formulas or other such things into your documentation for illustrative purposes (or if your project requires installation instructions). You can insert code by placing three backticks (```) above and below the code breakout. Like this:

  ```
  if (noCoffee)
  {
    coffeePot.refill();
  }
  ```
  If you want to add a very short snippet of code into a paragraph, you can instead use single Backtick, `Like this!`.

  Please let us know if you need help doing anything else in Markdown!
</details>

## Week 1 - Selecting a Project

Complete the "Choose a Topic" survey in iLearn and paste the details here.

Topic Chosen: Learn about Physics
I had lowered the choices to animation or physics and I ended up with choosing physics since it interested me more and I thought that using physics could be a cool thing to use in games I make in the future.
https://www.youtube.com/watch?v=3lBYVSplAuo
This YouTube video is an introduction to some of the basics of physics implemented into unity. There is stuff about kinematics, forces, all different kinds of basic forces like gravity, air resistance and friction. There are some equations given to figure out how to find certain forces like force equals mass times acceleration. I think this video will help me to further my knowledge of physics and how to use them in the unity engine.

## Week 2 - Narrowing Focus & Tool Familiarisation

You need to have accepted this assignment repo and made a post here identifying a resource relevant to your topic.
https://learn.unity.com/tutorial/lesson-1-forces?uv=2022.3&projectId=5d038ae2edbc2a3778121440#65bccda0edbc2a2f6a5283a6
Unity Worksheet
The formula to calculate force is Force = Mass x Acceleration
The formula to calculate velocity is Velocity = Change in distance/Change in time
The formula to calculate acceleration is Acceleration = Change in velocity/Change in time
When the weight force is higher or equal to the spring force, the ball will not launch
This does not work because the weight force and spring force are cancelling each other out so therefore the ball cannot move
![Not enough spring force.](Images/spring.png)
Resultant Force = 249N Mass = 10 so Acceleration = 249/10 (24.9m/s^2)
![Caclulating acceleration of ball at release.](Images/catapult.png)
Distance = 7.7m Time = 1.25s Velocity = 7.7/1.25m/s
![Caclulating average velocity of ball.](Images/velocity.png)
The velocity in the x-axis will not change since there are no forces acting upon it that affects the x-axis
![Playing around with mass and spring force.](Images/testingCatapult.png)
The four kinematic equations are:
1. Final Velocity = Inital Velocity + Acceleration x Time
2. Displacement = ((Initial Velocity + Final Velocity)/2) x Time
3. Displacement = 0.5 x Acceleration x Time^2 + Initial Velocity x Time + Initial Displacement
4. Final Velocity^2 = Initial Velocity^2 + 2 x Acceleration x Displacement

The cannonball's kinetic energy converts to potential energy while it rises but the opposite happens when it is falling.
![Calculating vertical velocity.](Images/energy.png)
4.75 x 0.707 = 3.36
Vi = 4.75m/s t = 0.48s a = 9.81m/s^2 Viy = 3.36m/s
3.36 - 0.48 x 9.81 = -1.344m/s Final Velocity
The vertical velocity is close to zero but it should be zero. The energy state of the ball would have gravitational potential energy at its max and vertical kinetic enery would be at its minimum but there would still be some kinetic energy moving the ball horizontally.
I didn't attempt the second equation question but I assume that the answer would have been colse to 9.81 which is Earth's gravity's acceleration and would reveal that the movement of the ball is being affected by gravity.
The minimum mass needed to knock all the boxes is 20 and the spring force is 10600
![Calculating minimum mass and spring force.](Images/boxes.png)

## Week 3 - Research (Reading & Prototyping)

Goal of the week: Find different approaches of physics
https://mikhail-szugalew.medium.com/simulating-gravity-in-unity-ae8258a80b6d
![Orbit doesn't work with regular physics.](Images/orbitFail.png)

This person shows a way to simulate planetary orbits in unity using scripts since the physics engine only functions as if gravity is on earth and wouldn't make orbits possible. Mikhail uses the Gravitational Constant = 6.67408 × 10^–11 m³ kg^-1 s^-2 to help figure out the force of gravity by inputting it into Newton's law of universal gravitation which states that the force of gravity is equal to the gravitational constant times the mass of object 1 times the mass of object 2 divided by the square of the distance between the two. They use a function to calculate the force of gravity by using newton's law apply it every fixedupdate. 
![Orbit working with scripted physics.](Images/orbit.png)
https://discussions.unity.com/t/implementing-friction/189936
This unity discussion shows me another way to implement friction using scripts rather than the physics engine by using a vector3.lerp or multiplying the velocity by a decimal on every frame to simulate friction instead of using a physics material.
https://discussions.unity.com/t/air-resistance/785861
This unity discussion shows me how to apply drag/air resistance with a script and not the physics engine by using the drag equation and applying it in the opposite direction that the object is moving.
https://learn.unity.com/tutorial/intro-to-the-unity-physics-engine-2019-3#
This intro to the physics engine shows me the basics of how unity physics was intended to work and how to use the physics engine to implement forces like gravity and friction.
I was researhing on a way to create a version of Newton's cradle to demonstrate the conservation of energy but it seems like unity is unable to do it in its physics engine and I could not find any code that could demonstrate this feature.
https://discussions.unity.com/t/newton-cradle-and-force-transfer/177339
This unity discussion has reccommended that we fake the physics and do the calculations ourselves.

## Week 4 - Research (Reading & Prototyping)

Worked on project proposal. Found 2 readings on physics in games. Finished project proposal video.

## Week 5 - Presentations (& research/rescoping)

https://bluebirdinternational.com/game-physics/
Diana Ipacs starts of by defining game physics and why they're important to video games. They give two examples of physic engines, Havok and PhysX by Nvidia. Then they talk about the basics of physics in game development, rigidbodies and soft bodies, particle systems, fluid dynamics, aerodynamics. They talk about the history of game physics from the late 1970s to the present and also about the recent advances in game physics then they try to predict the future of game dev.
https://www.youtube.com/watch?v=3lBYVSplAuo&t=1947s
This is the youtube video that I had first found when I started this unit and I think that it is a very reliable piece of information to use for the project as it is able to help me implement the forces into unity
https://www.researchgate.net/publication/332189167_Physics_in_Games
This reading talks about different games and how they were able to utilise physics like how portal was able to use gravity to create fun puzzles or how grow home uses air resistance 

## Week 6 - Presentations (& research/rescoping)

Rescoping
I thought about my main goal and thought that there wasn't enough forces that the Unity Physics Engine could do so I have decided to add some forces that the Unity Physics Engine can't do like buoyancy and magnetism. I tried to find more resources to use for the research report and decided that I will not be using the two sources I had previously found for the project proposal as they seemed a bit outdated to use. 
https://gamedesignskills.com/game-development/video-game-physics/#what-physics-do-you-need-to-make-video-games
Alexander Brazie talks in a lot pf details about game physics, he gives a history of game physics, talks about the importance of game physics, he shows examples of games that use physics well, briefly talks about physics engines then talks about basic physics systems in game development and finally talks about what physics would be needed in games
https://www.techspot.com/article/1960-video-game-physics/
Cal Jeffery starts of by highlighting the importance of video game physics then he briefly explains rigidbody physics, he talks about 2D and 3D video game physics with some example games and finally he talks about soft body physics like soft body solids and soft body particle systems.
Started Research Report, barely

## Week 7 - Research Report Finalisation

Did the research report after slight panic and contemplating choices but it worked out. Found a GDC talk that somewhat related to my topic. Bending the physics engine to your will by the creator of getting over it, Bennett Foddy. https://www.youtube.com/watch?v=NwPIoVW65pE&t=1102s

## Week 8 - Project Development

Started with checking if unity physics engine has inertia. It does.
![Start of Friction Testing.](Images/frictionTest.png)
I am now trying to test friction and play around with it.

## Mid-semster break 1 - Continued R&D
Worked on friction. Using unity's physics engine to implement friction is much easier which is the point of the physics engine. I have mostly successfully implemented friction with a script but there is an issue where the backward force would continue going since unity does not have anything to detect that a gameobject is moving. My method to find if the cube is moving doesn't work all the time since the short time that the cube stop isn't caught by fixedupdate.
I have implemented the UI to add force to the cubes and now I will try to make buttons to increase and decrease the friction of the planes. The buttons work and I had to make separate scripts to add force but it still uses the same button so that works out. I will work on the text UI which will show some relevant information. The text UI now shows the friction coefficient of both implementations, force needed and the amount of force that is added.
I think I will make each showcase in a different scene so it will be easier for me. Started working on my gravity script. Made the basics of the gravity script and now I will try to make terminal velocity.
![Gravity Script Mostly Done.](Images/gravity.png)
After making terminal velocity I had some issues when I was switch gravity's direction because the terminal velocity was only going in one direction which caused it to go the wrong way but I have now figured out that I can just make the terminal velocity go in the opposite direction alongside the switch directions method. After implemented the different direactions of gravity and axes, I made a way to increase and decrease the force of gravity within a limit. 
![Gravity Script Done.](Images/gravityCollision.png)
I had to make a separate script to change the gravity for the cube using the unity physics engine which is pretty similar to how I made my script so it was easy to do. I then script each script to change the panel to show the relevant statistics for both objects. I realised that I was doing gravity with drag so I removed terminal velocity from the gravity script and will be doing it in a different drag script which I have started. When I was attempting to implement drag, I ran into an issue with the colliders where it was storing the wrong cube's rigidbody but I have now fixed it so that it stores the rigidbody of the cube using 0 drag. 
```
void OnTriggerStay(Collider collider)
    {
        if(collider.GetComponent<Rigidbody>().drag == 0)
        {
            rb = collider.GetComponent<Rigidbody>();
            tf = collider.GetComponent<Transform>();
            rb.AddForce(0, dg, 0);
        }
    }
```

## Mid-semster break 1 - Continued R&D

Drag script now caps the velocity at terminal velocity although the cube will never reach the terminal velocity but it will get very close. I had to increase the fall distance of the cube so there would be a more visible difference. 
![Drag Script Done.](Images/drag.png)
I had to create a separate script again for the physics engine's drag which uses linear drag unlike my quadratic drag and I was unable to find out how unity calculates terminal velocity so that won't be shown in the panel. It also seems like the physics engine's gravity doesn't take mass into account so chagning the mass in the drag script for unity drag doesn't change anything. I have changed the gravity script to factor mass into the calculations so it now looks more realistic. I also fixed an issue in drag where it wouldn't move when it had reached terminal velocity and reset the position. For buoyancy I had to make sure the buoyancy script was working before I made all the methods to adjust the parameters which took me awhile to do since there was many issues happening like forces going the wrong way or too much force being applied and it resulted in many strange behaviours.
![Buoyancy Error.](Images/buoyancy.png)
There was also an error where the script didn't activate the part when both densities were equal so it would continue going up or down and I think this was due to unity's floating point precision so I had to give it a bit of leniency to the if statement, `else if(Mathf.Abs(rb.mass - density) < 0.01f)`. I think finding how much of the cube would be above the water level was the hardest part to get right since I did some reasearch and it said that it would the percentage of the object's average density/the liquid's density and I had to figure out a way to find out how the script was going to handle that which is this:
```
else if(rb.mass < density)
        {
            Transform tf = collider.GetComponent<Transform>();
            float submergedFraction = rb.mass / density;
            float cubePositionY = tf.position.y;
            float floatPoint = 20f - submergedFraction;
            if(cubePositionY - 0.5f >= floatPoint)
            {
                tf.position = new Vector3(tf.position.x, floatPoint + 0.5f, tf.position.z);
            }
            else
            {
                rb.AddForce(Vector3.up * (buoyant - weight));
                rb.AddForce(0, -dg, 0);
            }
        }
```
I figured this out before fixing the density = density problem since it was a more imporant part of the script. When I first started writing this script, I had thought that I could use the physics engine's gravity but I think that may have caused some issues so I just decided to implement my own alongside drag as well. Now everything works mostly fine and I think that it was a very interesting thing to create. I also added a reset position button as a precaution just in case the cube goes missing. I created 2 scripts at first but thought they could just be one script instead so I combined them.
![Buoyancy Script Done.](Images/completeBuoyancy.png)
I decided to go back to the friction scene to improve upon it so now the friction force is always applied in the opposite direction of the velocity so it will only pbe applied when the cube is moving.
```
Vector3 frictionForce = -rb.velocity.normalized * (rb.mass * 9.81f * (kineticF + otherKinetic) / 2f);
        rb.AddForce(frictionForce);
```
I also made it so that you could adjust the amount of force that is being applied to the cube.

## Week 9 - Project Development

Wanted to start my analysis of script vs physics engine but encountered an issue in the friction scene so I changed it up a bit more. I changed the reset button to go on the cube instead of the button and serialised the button in the script. The scripted friction will now stop moving when the velocity goes under 0.02 since it seemed to keep moving but at a pace underneath this value. I also changed the max force that can be applied to 60.
![Friction Scene After the Updates.](Images/newFrictionScene.png)
I removed mass from gravity scene since I remembered that mass only affects gravity if there is drag.
I have started the setup of the magnet scene. I changed my mind and decided to make a single script for both poles. Originally, I wanted to make magnets that had both poles but that wasn't working out since unity didn't have the right colliders for them so I just made them separated. Implementing the magnets was not the hardest part of the scene since I thought that moving the magnets with the mouse would make it better so I tried to add a drag and drop script to this scene. At first I didn't realise that the UI canvas was interrupting the raycast so I made this method which would allow me to bypass the UI elements if the mouse was not hovering over any UI elements.
```
private bool IsPointerOverUIElement()
{
    return EventSystem.current.IsPointerOverGameObject();
}
```
Since this was something I wasn't really sure on how to do I put it on top priority before I started the magnets otherwise I would have changed the magnets to something else. 
![Magnet Scene.](Images/MagnetScene.png)
After I was finished with the drag and drop script and the magnet script, I thought that it would be better if the magnetic range could be seen so I decided to give the cubes a semi transparent sphere that could changer size alongside the range then I decided to add the friction into the magnet script. I couldn't just use the friction script so I used what I needed from the script and put it into the magnet script but I could still use the FrictionValues script so that was good. After the scripts were finished all I had to do was add the buttons and methods then assign them.
![Magnet Scene Done.](Images/completeMagnet.png)
I did some debugging on the magnet scene and made a change to the movecube script for the magnet combined with buoyancy scene. I also moved the reset cube a little lower since it was counting the sphere collider and I also added a mass change button.

## Week 10 - Project Development

While working on the combination of magnets and buoyancy, I had to rework the scripts so that it would work when combined together. An example is the canera switch script which I added to the magnet scene after altering the move cube script to need the new script. I came across many issues when I attempted to create this scene like the raycasting not working as intended because the water was in the way and there are still many issues with the script but it does work well enough, I will continue to debug it though. I have fixed most of the bugs in the scene though it may still be slightly buggy but I need to move onto the next scene. I have changed the move cube script so now it ignores objects with the Ignore Raycast layer with this code `if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~LayerMask.GetMask("Ignore Raycast")))`. I changed the buoyancy script to account for all the cubes in the water so now mass is properly changed on all cubes. I added a reset button instead of using a reset cube since the cubes could go flying up. Also I didn't use the magnetic force equation since it was too complex and I wouldn't have been able to create a proper magnetic field.
![Magnet + Buoyancy Scene Done.](Images/MagnetInWater.png)
For the next scene I would want to attempt to implement elasticity. I decided to add drag with elasticity since my project is about combining forces so I copied what I needed from the drag scene. 
![Elastic Scene Start.](Images/StartingElasticScene.png)
I added a line renderer so the connection between the cubes could be seen and I also gave both cubes the move cube script so the scene will be more interactive. The elastic scene was fairly simple, thanks to the elastic equation, and there doesn't seem to be any issues with it so I just added the adjustables and panel.
![Elastic Scene Done.](Images/ElasticComplete.png)
I decided to update the elastic scene and so I implemented drag in the elastic script instead since the drag script was only applying drag due to gravity.
![Elastic Update.](Images/ElasticUpdate.png)
I chose to combine magnets and elasticity for the final scene which was easy to do since all I had to change was the panel text in the magnet script.
```
if(otherScript != null)
{
    panel.text = string.Format("{0}\nMagnetic Force: {1}N\nMagnet Range: {2}m\nForce Needed: {3}N\nAverage Static Friction: {4}\nAverage Kinetic Friction: {5}\nMass: {6}kg", gameObject.name, magneticForce / distance, radius, forceNeeded, (staticF + otherStatic) / 2f, (kineticF + otherKinetic) / 2f, rb.mass);
}
else
{
    panel.text = string.Format("{0}\nMagnetic Force: {1}N\nMagnet Range: {2}m", gameObject.name, Mathf.Round(magneticForce / distance), radius);
}
```
![Final Scene Complete.](Images/Combo5Done.png)

## Week 11 - Project Evaluation

I touched up UI on scenes, I also added adjustable gravity in both elastic scenes. I added scene descriptions to all scenes.
![Scene 8 Description.](Images/description.png)
I created an evaluation survey.

## Week 12 - Project Evaluation

I changed a bit more UI and added an explanation on each force in the descriptions. I also did some evaluation tests.

## Week 13 - Project Report & Deliverables Finalisation

