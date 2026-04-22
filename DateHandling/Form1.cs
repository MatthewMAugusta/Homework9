using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DateHandling;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnCalculateDays_Click(object sender, EventArgs e)
    {
        // TODO: Add code to calculate the days until due date
        // Get the future date from the text box
        DateTime futureDate = DateTime.Parse(txtFutureDate.Text);

        // Get today's date
        DateTime today = DateTime.Today;

        // Calculate the difference
        TimeSpan timeUntilDue = futureDate - today;

        // Get the number of days
        int days = timeUntilDue.Days;

        // Diplay result
        MessageBox.Show(
            $"Current Date: {today.ToLongDateString()}\n\n" +
            $"Future Date: {futureDate.ToLongDateString()}\n\n" +
            $"Days until due: {days}",
            "Due Days Calculation"  // This is the window title bar
        );
    }

    private void btnCalculateAge_Click(object sender, EventArgs e)
    {
        // TODO: Add code to calculate the age
        // Get the birth date from the text box
        DateTime birthDate = DateTime.Parse(txtBirthDate.Text);

        // Get today's date
        DateTime today = DateTime.Today;

        // Start with the year difference
        int age = today.Year - birthDate.Year;

        // Check if birthday has occurred yet this year
        if (today < birthDate.AddYears(age))
        {
            age--;
        }

        // Display result
        MessageBox.Show(
            $"Current Date: {today.ToLongDateString()}\n\n" + 
            $"Birth Date: {birthDate.ToLongDateString()}\n\n" +
            $"Age: {age} years",
            "Age Calculation"  // This is the window title bar
        );
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
