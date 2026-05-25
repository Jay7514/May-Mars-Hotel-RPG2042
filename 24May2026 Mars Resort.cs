namespace May_Mars_Hotel_RPG2042
{
    public partial class FrmStart : Form
    {

        //Create Our Variables to Hold our Data Sets

        //Players Health
        int playerHealth = 100;

        //Money
        int spaceCredits = 100;
        public FrmStart()
        {
            InitializeComponent();
        }

        //private void FrmStart_Load(Object Sender, EventArgs e)
        //{
        //  // Call the function we made to update health and credits of our user.
        //  UpdateStats();

        //  // This will not show until it runs

        //  // Now lets set the first location of our dropdown locations
        // comboLocations.Items.Add("Space Station");

        //  // Now lets add another location of our user can go to
        // comboLocations.Items.Add("Mars Grand Resort");

        //  // Now let's make our combobox select a default location so it is not empty
        //comboLocations.SelectedIndex = 0;

        //  // Now lets make our combobox select a default location so it is not empty
        //lblStory.Text = "Welcome to Space Oasis Paradise Mars!!, please choose a destination on Mars to visit!!";

        //}

        //  Create a method that will update the stats

        private void UpdateStats()
        {
            // This updates stuff on our gui for us
            lblStats.Text = "Health: " + playerHealth.ToString() + " | Credits: " + spaceCredits.toString();
        }

        private void comboLocations_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Let's check and see what value is not selected
            if (comboLocations.SelectedItem.ToString() == "Space Station")
            {
                // So let's change the background image to the user's newly selected location
                this.BackgroundImage = Properties.Resources.mars_space_station_background;

                // Update our story so the user knows what is going on
                lblStory.Text = "You are NOW ABOARD Mars' most exciting Space Station.";
            }
            else if (comboLocations_SelectedItem.ToString() == "Mars Grand Resort")
            {
                // So let's change the background image to the user's newly selected location
                this.BackgroundImage = Properties.Resources.mars_motel_bkg;

                // Update our story so the user knows what is going on
                lblStory.Text = "You are now at a vintage resort on Mars where dreams are made and adventures are reality.";

            }
        }
        private void FrmStart_Load(object sender, EventArgs e)
        {
            // Call the function we made to update health and credits of our user.
            UpdateStats();

            //  This will not show until it runs.

            //  Now lets set the first location of our dropdown locations
            comboLocations.Items.Add("Space Station");

            //  Let's add another location our user can go to
            comboLocations.Items.Add("Mars Grand Resort");

            //  Now lets make our combobox select a default location so it is not empty
            comboLocations.SelectedIndex = 0;

            //  Now lets let our user know what is going on in the SIM
            lblStory.Text = "Welome to the most exciting place in the system! MARS GRAND RESORT!!, please choose a destination on Mars to visit.";


        }

        private void comboLocations_SelectedIndexChanged_1(object sender, EventArgs e)

            // Lets make something positive happen in our user's environment
            lblStory.Text = "You found an abandoned Ship! You sell it for scrap and get 20 Space Credit!";

            //Modify the amount in our user's bank account
            spaceCredits = spaceCredits + 20;
        }
        else if (eventRoll <= 5)
        {
            //something negative happens to our user
            lblStory.Text = "A rogue security droid fired at you! You lost 15 health.";

            //Now it costs our user some of their health
            playerHealth = playerHealth - 15;
        }

        // Refresh the display for our user
        UpdateStats();

        // Has our user player health dropped too low?
        if(playerHealth <= 0)
        {
                // Show a messagebox if our player has expired
            MessageBox        
