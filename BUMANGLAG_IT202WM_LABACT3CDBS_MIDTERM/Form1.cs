using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUMANGLAG_IT202WM_LABACT3CDBS_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // event handlers
        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            EvaluateAndDisplay();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            PerformReset();
        }

        // main function
        private void EvaluateAndDisplay()
        {
            if (!ValidateAllInputs(out double budget, out double cost, out string urgency,
                                  out int importance, out string risk))
            {
                return;
            }

            string affordability = CheckAffordability(budget, cost);

            double priorityScore = ComputePriority(importance, urgency);

            string riskEval = EvaluateRisk(risk);

            string finalDecision = GenerateDecision(affordability, priorityScore, riskEval);

            string explanation = GenerateExplanation(affordability, priorityScore, riskEval, finalDecision);

            DisplayResult(affordability, priorityScore, riskEval, finalDecision, explanation);
        }

        // input validation function
        private bool ValidateAllInputs(out double budget, out double cost, out string urgency,
                                       out int importance, out string risk)
        {
            budget = 0; cost = 0; urgency = ""; importance = 0; risk = "";

            // validate Budget
            if (IsEmpty(txtBudget.Text) || !IsNumeric(txtBudget.Text))
            {
                MessageBox.Show("Please enter a valid numeric value for Budget.", "Input Error");
                txtBudget.Focus();
                return false;
            }
            budget = Convert.ToDouble(txtBudget.Text);

            // validate Cost
            if (IsEmpty(txtCost.Text) || !IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Please enter a valid numeric value for Estimated Cost.", "Input Error");
                txtCost.Focus();
                return false;
            }
            cost = Convert.ToDouble(txtCost.Text);

            // validate urgency
            if (cmbUrgency.SelectedItem == null)
            {
                MessageBox.Show("Please select an Urgency Level.", "Input Error");
                cmbUrgency.Focus();
                return false;
            }
            urgency = cmbUrgency.SelectedItem.ToString();

            // validate importance
            if (IsEmpty(txtImportance.Text) || !IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Please enter a valid number for Importance (1-10).", "Input Error");
                txtImportance.Focus();
                return false;
            }
            importance = Convert.ToInt32(txtImportance.Text);
            if (importance < 1 || importance > 10)
            {
                MessageBox.Show("Importance must be between 1 and 10.", "Input Error");
                txtImportance.Focus();
                return false;
            }

            // validate risk
            if (cmbRisk.SelectedItem == null)
            {
                MessageBox.Show("Please select a Risk Level.", "Input Error");
                cmbRisk.Focus();
                return false;
            }
            risk = cmbRisk.SelectedItem.ToString();

            return true;
        }

        // helpers for validation
        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        // financial feasibility function
        private string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget)
            {
                return "Affordable";
            }
            else if (cost <= budget * 1.2)
            {
                return "Critical";
            }
            else
            {
                return "Not Affordable";
            }
        }

        // priority score computation function
        private double ComputePriority(int importance, string urgency)
        {
            double urgencyWeight = 0;
            switch (urgency)
            {
                case "Low": urgencyWeight = 0.5; break;
                case "Medium": urgencyWeight = 1.0; break;
                case "High": urgencyWeight = 1.5; break;
            }
            return importance * urgencyWeight;
        }

        // risk eval function
        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low": return "Safe";
                case "Medium": return "Moderate";
                case "High": return "High Risk";
                default: return "Unknown";
            }
        }

        // decision maker
        private string GenerateDecision(string affordability, double priorityScore, string riskEval)
        {
            // critical affordability: overrides all but high risk cases
            if (affordability == "Critical")
            {
                if (riskEval == "High Risk") return "Delay Decision";
                return "Proceed with Caution";
            }

            // not affordable: not recommended unless very high priority and low risk
            if (affordability == "Not Affordable")
            {
                if (priorityScore > 12 && riskEval == "Safe")
                    return "Proceed with Caution";
                return "Not Recommended";
            }

            // affordable: generally recommended, but high risk may require caution
            if (affordability == "Affordable")
            {
                if (riskEval == "High Risk")
                {
                    if (priorityScore > 10) return "Proceed with Caution";
                    return "Delay Decision";
                }

                if (priorityScore >= 7) return "Proceed Immediately";
                return "Proceed with Caution";
            }

            return "Delay Decision"; // last resort default
        }

        // explanation generator
        private string GenerateExplanation(string affordability, double priorityScore, string riskEval, string decision)
        {
            string explanation = "";

            // financial context
            if (affordability == "Affordable")
                explanation += "Financially, this is well within your means. ";
            else if (affordability == "Critical")
                explanation += "Financially, this is a stretch and may cause strain. ";
            else
                explanation += "This item exceeds your current budget significantly. ";

            // priority
            explanation += $"With a calculated priority score of {priorityScore:F1}, ";
            if (priorityScore >= 10)
                explanation += "this is a high-priority matter. ";
            else
                explanation += "this is a moderate to low priority matter. ";

            // risk
            explanation += $"The assessed risk is {riskEval}. ";

            // decision
            explanation += $"Therefore, the recommended action is to '{decision}'.";

            return explanation;
        }

        // display function
        private void DisplayResult(string affordability, double priorityScore, string riskEval,
                                   string decision, string explanation)
        {
            lblOutput.Text =
                $"AFFORDABILITY: {affordability}\n" +
                $"PRIORITY SCORE: {priorityScore:F1}\n" +
                $"RISK LEVEL: {riskEval}\n" +
                $"-----------------------------\n" +
                $"DECISION: {decision}\n\n" +
                $"EXPLANATION:\n{explanation}";
        }

        // reset function
        private void PerformReset()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;
            lblOutput.Text = "Results will appear here...";
            txtBudget.Focus();
        }
    }
}
