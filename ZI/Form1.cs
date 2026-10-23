using ZI.methods;

namespace ZI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Method_Load(object sender, EventArgs e)
        {
            var methods = new List<Cipher>
            {
                new MethodSubstitution(),
                new MethodRearrangement(),
                new MethodGaming(),
                new AlgorithmDES()
            };

            cbChoiceMethod.DataSource = methods;
            cbChoiceMethod.DisplayMember = "Name";
            cbChoiceMethod.SelectedIndex = 0;
            cbChoiceMethod_SelectedIndexChanged(null, null);
            rtbOpenText.TextChanged += Input_Changed;
            tbKey.TextChanged += Input_Changed;
            Input_Changed(null, null);
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            var chiper = (Cipher)cbChoiceMethod.SelectedItem;
            string result = chiper.Encrypt(rtbOpenText.Text, tbKey.Text);
            rtbResult.Text = result;
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            var chiper = (Cipher)cbChoiceMethod.SelectedItem;
            string result = chiper.Decrypt(rtbOpenText.Text, tbKey.Text);
            rtbResult.Text = result;
        }

        private void cbChoiceMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChoiceMethod.SelectedItem is Cipher cipher)
            {
                this.BackColor = cipher.ThemeColor;

                lblOpenText.ForeColor = cipher.TextColor;
                lblKey.ForeColor = cipher.TextColor;
                lblResult.ForeColor = cipher.TextColor;

                btnEncrypt.BackColor = cipher.TextColor;
                btnEncrypt.ForeColor = Color.White;
                btnDecrypt.BackColor = cipher.TextColor;
                btnDecrypt.ForeColor = Color.White;

                btnEncrypt.FlatStyle = FlatStyle.Flat;
                btnEncrypt.FlatAppearance.BorderSize = 0;
                btnDecrypt.FlatStyle = FlatStyle.Flat;
                btnDecrypt.FlatAppearance.BorderSize = 0;

                lblKey.Text = "Ключ:";
                tbKey.PlaceholderText = cipher.KeyHint;

                cbChoiceMethod.BackColor = Color.White;
            }
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            if (cbChoiceMethod.SelectedItem is Cipher cipher)
            {
                string error = cipher.Validate(rtbOpenText.Text, tbKey.Text, isEncrypt: true);

                if (error != null)
                {
                    lblResult.Text = error; 
                    lblResult.ForeColor = Color.Red; 

                    btnEncrypt.Enabled = false; 
                    btnDecrypt.Enabled = false;
                }
                else
                {
                    lblResult.Text = "Результат:"; 
                    lblResult.ForeColor = cipher.TextColor; 

                    btnEncrypt.Enabled = true; 
                    btnDecrypt.Enabled = true;
                }
            }
        }
    }
}
