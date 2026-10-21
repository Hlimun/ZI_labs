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
    }
}
