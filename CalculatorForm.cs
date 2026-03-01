using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    /// <summary>
    /// Main calculator form that provides a simple calculator interface
    /// with basic arithmetic operations (addition, subtraction, multiplication, division)
    /// and calculation history tracking.
    /// </summary>
    public partial class CalculatorForm : Form
    {
        // UI Controls - Input fields
        private TextBox number1TextBox;      // Text box for entering the first number
        private TextBox number2TextBox;      // Text box for entering the second number
        
        // UI Controls - Operation buttons
        private Button addButton;            // Button to perform addition
        private Button subtractButton;       // Button to perform subtraction
        private Button multiplyButton;       // Button to perform multiplication
        private Button divideButton;         // Button to perform division
        
        // UI Controls - Utility buttons
        private Button clearButton;          // Button to clear all inputs and results
        private Button viewHistoryButton;    // Button to open the calculation history window
        
        // UI Controls - Display
        private Label resultLabel;           // Label to display calculation results or error messages

        // Data members - Store calculation values
        private double firstNumber;          // Parsed value from number1TextBox
        private double secondNumber;         // Parsed value from number2TextBox
        private double calculationResult;    // Result of the arithmetic operation
        
        // Data members - History tracking
        private List<string> calculationHistory;  // List to store all calculation history with timestamps

        /// <summary>
        /// Constructor for CalculatorForm. Initializes the calculation history list
        /// and sets up the user interface.
        /// </summary>
        public CalculatorForm()
        {
            // Initialize the history list to store calculation records
            calculationHistory = new List<string>();
            // Set up all UI components (text boxes, buttons, labels, etc.)
            InitializeComponent();
        }

        /// <summary>
        /// Initializes and configures all UI components of the calculator form.
        /// Sets up text boxes, buttons, labels, and their properties.
        /// </summary>
        private void InitializeComponent()
        {
            // Configure the main form window properties
            this.Text = "Simple Calculator";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;  // Center the window on screen
            this.BackColor = Color.LightGray;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;   // Prevent resizing
            this.MaximizeBox = false;  // Disable maximize button
            this.MinimizeBox = true;   // Enable minimize button

            // Create and configure the first number input text box
            number1TextBox = new TextBox();
            number1TextBox.Location = new Point(50, 30);
            number1TextBox.Size = new Size(150, 25);
            number1TextBox.Font = new Font("Arial", 12);
            number1TextBox.TextAlign = HorizontalAlignment.Center;  // Center-align the text
            number1TextBox.PlaceholderText = "Enter first number";
            number1TextBox.TextChanged += NumberTextBox_TextChanged;  // Enable/disable buttons when text changes
            this.Controls.Add(number1TextBox);

            // Create and configure the second number input text box
            number2TextBox = new TextBox();
            number2TextBox.Location = new Point(200, 30);
            number2TextBox.Size = new Size(150, 25);
            number2TextBox.Font = new Font("Arial", 12);
            number2TextBox.TextAlign = HorizontalAlignment.Center;
            number2TextBox.PlaceholderText = "Enter second number";
            number2TextBox.TextChanged += NumberTextBox_TextChanged;  // Enable/disable buttons when text changes
            this.Controls.Add(number2TextBox);

            // Create and configure the addition button
            addButton = new Button();
            addButton.Text = "+";
            addButton.Location = new Point(50, 80);
            addButton.Size = new Size(70, 40);
            addButton.Font = new Font("Arial", 16, FontStyle.Bold);
            addButton.BackColor = Color.LightBlue;
            addButton.ForeColor = Color.DarkBlue;
            addButton.Click += AddButton_Click;  // Event handler for addition operation
            this.Controls.Add(addButton);

            // Create and configure the subtraction button
            subtractButton = new Button();
            subtractButton.Text = "−";
            subtractButton.Location = new Point(130, 80);
            subtractButton.Size = new Size(70, 40);
            subtractButton.Font = new Font("Arial", 16, FontStyle.Bold);
            subtractButton.BackColor = Color.LightGreen;
            subtractButton.ForeColor = Color.DarkGreen;
            subtractButton.Click += SubtractButton_Click;  // Event handler for subtraction operation
            this.Controls.Add(subtractButton);

            // Create and configure the multiplication button
            multiplyButton = new Button();
            multiplyButton.Text = "×";
            multiplyButton.Location = new Point(210, 80);
            multiplyButton.Size = new Size(70, 40);
            multiplyButton.Font = new Font("Arial", 16, FontStyle.Bold);
            multiplyButton.BackColor = Color.LightYellow;
            multiplyButton.ForeColor = Color.DarkOrange;
            multiplyButton.Click += MultiplyButton_Click;  // Event handler for multiplication operation
            this.Controls.Add(multiplyButton);

            // Create and configure the division button
            divideButton = new Button();
            divideButton.Text = "÷";
            divideButton.Location = new Point(290, 80);
            divideButton.Size = new Size(70, 40);
            divideButton.Font = new Font("Arial", 16, FontStyle.Bold);
            divideButton.BackColor = Color.LightCoral;
            divideButton.ForeColor = Color.DarkRed;
            divideButton.Click += DivideButton_Click;  // Event handler for division operation
            this.Controls.Add(divideButton);

            // Create and configure the result display label
            resultLabel = new Label();
            resultLabel.Text = "Result will appear here";
            resultLabel.Location = new Point(50, 150);
            resultLabel.Size = new Size(300, 30);
            resultLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;  // Center the text
            resultLabel.BackColor = Color.White;
            resultLabel.BorderStyle = BorderStyle.FixedSingle;  // Add border for better visibility
            this.Controls.Add(resultLabel);

            // Create and configure the clear button
            clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Location = new Point(50, 200);
            clearButton.Size = new Size(120, 35);
            clearButton.Font = new Font("Arial", 11, FontStyle.Bold);
            clearButton.BackColor = Color.LightYellow;
            clearButton.ForeColor = Color.DarkOrange;
            clearButton.Click += ClearButton_Click;  // Event handler to clear all inputs
            this.Controls.Add(clearButton);

            // Create and configure the view history button
            viewHistoryButton = new Button();
            viewHistoryButton.Text = "View History";
            viewHistoryButton.Location = new Point(230, 200);
            viewHistoryButton.Size = new Size(120, 35);
            viewHistoryButton.Font = new Font("Arial", 11, FontStyle.Bold);
            viewHistoryButton.BackColor = Color.LightGreen;
            viewHistoryButton.ForeColor = Color.DarkGreen;
            viewHistoryButton.Click += ViewHistoryButton_Click;  // Event handler to open history window
            this.Controls.Add(viewHistoryButton);

            // Create and configure the title label at the top of the form
            Label titleLabel = new Label();
            titleLabel.Text = "Simple Calculator";
            titleLabel.Location = new Point(50, 5);
            titleLabel.Size = new Size(300, 20);
            titleLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(titleLabel);
        }

        /// <summary>
        /// Validates that both input text boxes contain valid numeric values.
        /// Parses the text values and stores them in firstNumber and secondNumber.
        /// </summary>
        /// <returns>True if both inputs are valid numbers, false otherwise</returns>
        private bool ValidateInputs()
        {
            // Try to parse the first number from the text box
            if (double.TryParse(number1TextBox.Text, out firstNumber))
            {
                // If first number is valid, try to parse the second number
                if (double.TryParse(number2TextBox.Text, out secondNumber))
                {
                    return true;  // Both numbers are valid
                }
                else
                {
                    // Second number is invalid - display error message
                    resultLabel.Text = "Error: Second number is invalid. Please enter a valid number.";
                    resultLabel.ForeColor = Color.Red;
                    return false;
                }
            }
            else
            {
                // First number is invalid - display error message
                resultLabel.Text = "Error: First number is invalid. Please enter a valid number.";
                resultLabel.ForeColor = Color.Red;
                return false;
            }
        }

        /// <summary>
        /// Performs addition operation on two numbers.
        /// </summary>
        /// <param name="num1">First number</param>
        /// <param name="num2">Second number</param>
        /// <returns>Sum of num1 and num2</returns>
        private double PerformAddition(double num1, double num2)
        {
            return num1 + num2;
        }

        /// <summary>
        /// Performs subtraction operation on two numbers.
        /// </summary>
        /// <param name="num1">First number (minuend)</param>
        /// <param name="num2">Second number (subtrahend)</param>
        /// <returns>Difference of num1 and num2</returns>
        private double PerformSubtraction(double num1, double num2)
        {
            return num1 - num2;
        }

        /// <summary>
        /// Performs multiplication operation on two numbers.
        /// </summary>
        /// <param name="num1">First number</param>
        /// <param name="num2">Second number</param>
        /// <returns>Product of num1 and num2</returns>
        private double PerformMultiplication(double num1, double num2)
        {
            return num1 * num2;
        }

        /// <summary>
        /// Performs division operation on two numbers.
        /// Note: Division by zero should be checked before calling this method.
        /// </summary>
        /// <param name="num1">First number (dividend)</param>
        /// <param name="num2">Second number (divisor)</param>
        /// <returns>Quotient of num1 divided by num2</returns>
        private double PerformDivision(double num1, double num2)
        {
            return num1 / num2;
        }

        /// <summary>
        /// Event handler for the addition button click.
        /// Validates inputs, performs addition, displays result, and adds to history.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that both inputs are valid numbers
                if (ValidateInputs())
                {
                    // Perform the addition operation
                    calculationResult = PerformAddition(firstNumber, secondNumber);
                    // Format the calculation as a string for display
                    string calculationText = $"{firstNumber} + {secondNumber} = {calculationResult}";
                    // Display the result to the user
                    resultLabel.Text = $"Result: {calculationText}";
                    resultLabel.ForeColor = Color.Black;
                    // Save this calculation to history
                    AddToHistory(calculationText);
                    // Update button states based on current input
                    EnableCalculatorControls(true);
                }
            }
            catch (OverflowException ex)
            {
                // Handle case where result exceeds maximum value
                resultLabel.Text = $"Error: Calculation result is too large. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                resultLabel.Text = $"Error: An unexpected error occurred. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Event handler for the subtraction button click.
        /// Validates inputs, performs subtraction, displays result, and adds to history.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void SubtractButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that both inputs are valid numbers
                if (ValidateInputs())
                {
                    // Perform the subtraction operation
                    calculationResult = PerformSubtraction(firstNumber, secondNumber);
                    // Format the calculation as a string for display
                    string calculationText = $"{firstNumber} − {secondNumber} = {calculationResult}";
                    // Display the result to the user
                    resultLabel.Text = $"Result: {calculationText}";
                    resultLabel.ForeColor = Color.Black;
                    // Save this calculation to history
                    AddToHistory(calculationText);
                    // Update button states based on current input
                    EnableCalculatorControls(true);
                }
            }
            catch (OverflowException ex)
            {
                // Handle case where result exceeds maximum value
                resultLabel.Text = $"Error: Calculation result is too large. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                resultLabel.Text = $"Error: An unexpected error occurred. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Event handler for the multiplication button click.
        /// Validates inputs, performs multiplication, displays result, and adds to history.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void MultiplyButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that both inputs are valid numbers
                if (ValidateInputs())
                {
                    // Perform the multiplication operation
                    calculationResult = PerformMultiplication(firstNumber, secondNumber);
                    // Format the calculation as a string for display
                    string calculationText = $"{firstNumber} × {secondNumber} = {calculationResult}";
                    // Display the result to the user
                    resultLabel.Text = $"Result: {calculationText}";
                    resultLabel.ForeColor = Color.Black;
                    // Save this calculation to history
                    AddToHistory(calculationText);
                    // Update button states based on current input
                    EnableCalculatorControls(true);
                }
            }
            catch (OverflowException ex)
            {
                // Handle case where result exceeds maximum value
                resultLabel.Text = $"Error: Calculation result is too large. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                resultLabel.Text = $"Error: An unexpected error occurred. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Event handler for the division button click.
        /// Validates inputs, checks for division by zero, performs division, displays result, and adds to history.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void DivideButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that both inputs are valid numbers
                if (ValidateInputs())
                {
                    // Check for division by zero before performing the operation
                    if (secondNumber == 0)
                    {
                        throw new DivideByZeroException("Cannot divide by zero. Please enter a non-zero second number.");
                    }
                    // Perform the division operation
                    calculationResult = PerformDivision(firstNumber, secondNumber);
                    // Format the calculation as a string for display
                    string calculationText = $"{firstNumber} ÷ {secondNumber} = {calculationResult}";
                    // Display the result to the user
                    resultLabel.Text = $"Result: {calculationText}";
                    resultLabel.ForeColor = Color.Black;
                    // Save this calculation to history
                    AddToHistory(calculationText);
                    // Update button states based on current input
                    EnableCalculatorControls(true);
                }
            }
            catch (DivideByZeroException ex)
            {
                // Handle division by zero error specifically
                resultLabel.Text = $"Error: {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
            catch (OverflowException ex)
            {
                // Handle case where result exceeds maximum value
                resultLabel.Text = $"Error: Calculation result is too large. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                resultLabel.Text = $"Error: An unexpected error occurred. {ex.Message}";
                resultLabel.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Event handler for the clear button click.
        /// Clears all inputs and resets the calculator to its initial state.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearCalculator();
        }

        /// <summary>
        /// Event handler for the view history button click.
        /// Opens a new window displaying the calculation history.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void ViewHistoryButton_Click(object sender, EventArgs e)
        {
            OpenHistoryForm();
        }

        /// <summary>
        /// Clears all input fields and resets the result label to its default state.
        /// Also disables all operation buttons.
        /// </summary>
        private void ClearCalculator()
        {
            // Clear both input text boxes
            number1TextBox.Clear();
            number2TextBox.Clear();
            // Reset the result label to default text
            resultLabel.Text = "Result will appear here";
            resultLabel.ForeColor = Color.Black;
            // Disable all operation buttons since there's no input
            EnableCalculatorControls(false);
        }

        /// <summary>
        /// Enables or disables the operation buttons based on whether inputs are provided.
        /// </summary>
        /// <param name="enabled">If true, buttons are enabled only when both text boxes have content.
        ///                        If false, all buttons are disabled.</param>
        private void EnableCalculatorControls(bool enabled)
        {
            if (enabled)
            {
                // Enable buttons only if both text boxes have non-empty content
                bool hasValidInputs = !string.IsNullOrWhiteSpace(number1TextBox.Text) && 
                                      !string.IsNullOrWhiteSpace(number2TextBox.Text);
                addButton.Enabled = hasValidInputs;
                subtractButton.Enabled = hasValidInputs;
                multiplyButton.Enabled = hasValidInputs;
                divideButton.Enabled = hasValidInputs;
            }
            else
            {
                // Disable all operation buttons
                addButton.Enabled = false;
                subtractButton.Enabled = false;
                multiplyButton.Enabled = false;
                divideButton.Enabled = false;
            }
        }

        /// <summary>
        /// Adds a calculation entry to the history list with a timestamp.
        /// </summary>
        /// <param name="calculation">The calculation string to add (e.g., "5 + 3 = 8")</param>
        private void AddToHistory(string calculation)
        {
            // Add the calculation with current date and time to the history list
            calculationHistory.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {calculation}");
        }

        /// <summary>
        /// Event handler for when text changes in either number input text box.
        /// Updates the enabled state of operation buttons based on current input.
        /// </summary>
        /// <param name="sender">The text box that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void NumberTextBox_TextChanged(object sender, EventArgs e)
        {
            // Re-evaluate button states when input changes
            EnableCalculatorControls(true);
        }

        /// <summary>
        /// Opens a new HistoryForm window to display all calculation history.
        /// The history is passed to the form so it can display the calculations.
        /// </summary>
        private void OpenHistoryForm()
        {
            // Create and show the history form as a modal dialog
            HistoryForm historyForm = new HistoryForm(calculationHistory);
            historyForm.ShowDialog();
        }
    }
}
