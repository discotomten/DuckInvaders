using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.Design.AxImporter;

namespace DuckInvaders
{
    public class Options
    {
        public static void SetAvatar()
        {
            //TODO: Logik för att byta avatar
            int selectedAvatar = 0;
            int chosenAvatar = selectedAvatar;


        }
        public void MenuUpdate(Game1 game)
        {
            //Kollar vad nuvarande tilltånd är för keyboard
            currentKeyboard = Keyboard.GetState();

            //Minskar selectedOption om vi trycker på uppåtpil
            if (IsKeyPressed(Keys.Up))
            {
                selectedOption--;
            }

            //Ökar selectedOption om vi trycker på nedåtpil
            if (IsKeyPressed(Keys.Down))
            {
                selectedOption++;
            }

            //Säkerställer att vi inte är utanför "längden" på listan av options
            if (selectedOption < 0)
            {
                selectedOption = options.Count - 1;
            }
            else if (selectedOption >= options.Count)
            {
                selectedOption = 0;
            }

            //Väljer ett menyval med "Enter" -> går till case och logik beroende på vilket option
            if (IsKeyPressed(Keys.Enter))
            {
                switch (selectedOption)
                {
                    case 0:
                        break;
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                }
                /* Här triggas eventet som hanterar menyvalet, 
                 behåller ändå switchen utifall vi vill ha någon särskild logik innan vi kallar på eventet
                och kommer in i GameState för menyvalet
                 */
                OnMenuOptionSelected?.Invoke(selectedOption);
            }

            //sätt previous till den här omgångens keyboard
            previousKeyboard = currentKeyboard;

        }
        public static void ChangeColour()
        {
            //TODO: Logik för att ändra färg på avatar
        }
    }
}
