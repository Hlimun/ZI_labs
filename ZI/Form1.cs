using ZI.methods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ZI
{
    public partial class Form1 : Form
    {
        private ICipher CurrentCypher { get; set; }

        private bool _isEncrypt = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Method_Load(object sender, EventArgs e)
        {
            var methods = new List<ICipher>
            {
                new MethodSubstitution(),
                new MethodRearrangement(),
                new MethodGaming(),
                new AlgorithmDES()
            };

            cbChoiceMethod.DisplayMember = "Name";
            cbChoiceMethod.DataSource = methods;
            cbChoiceMethod.SelectedIndex = 0;
            rtbOpenText.TextChanged += Input_Changed;
            tbKey.TextChanged += Input_Changed;
            Input_Changed(null, null);
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            _isEncrypt = true;
            ProcessAction();
            //var chiper = (ICipher)cbChoiceMethod.SelectedItem;
            //string result = chiper.Encrypt(rtbOpenText.Text, tbKey.Text);
            //rtbResult.Text = result;
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            _isEncrypt = false;
            ProcessAction();
            //var chiper = (ICipher)cbChoiceMethod.SelectedItem;
            //string result = chiper.Decrypt(rtbOpenText.Text, tbKey.Text);
            //rtbResult.Text = result;
        }

        private void cbChoiceMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentCypher = (ICipher)cbChoiceMethod.SelectedItem;

            this.BackColor = CurrentCypher.ThemeColor;

            lblOpenText.ForeColor = CurrentCypher.TextColor;
            lblKey.ForeColor = CurrentCypher.TextColor;
            lblResult.ForeColor = CurrentCypher.TextColor;

            btnEncrypt.BackColor = CurrentCypher.TextColor;
            btnEncrypt.ForeColor = Color.White;
            btnDecrypt.BackColor = CurrentCypher.TextColor;
            btnDecrypt.ForeColor = Color.White;

            btnEncrypt.FlatStyle = FlatStyle.Flat;
            btnEncrypt.FlatAppearance.BorderSize = 0;
            btnDecrypt.FlatStyle = FlatStyle.Flat;
            btnDecrypt.FlatAppearance.BorderSize = 0;

            lblKey.Text = "Ключ:";
            tbKey.PlaceholderText = CurrentCypher.KeyHint;

            cbChoiceMethod.BackColor = Color.White;
        }

        private void ProcessAction()
        {
            string text = rtbOpenText.Text;
            string key = tbKey.Text;

            if (!CurrentCypher.TryValidate(text, key, _isEncrypt, out var exc))
            {
                rtbOpenText.ForeColor = Color.Red;
                lblResult.Text = exc.Message;
                lblResult.ForeColor = Color.Red;
                return;
            }

            rtbOpenText.ForeColor = CurrentCypher.TextColor;
            lblResult.Text = "Результат:";
            lblResult.ForeColor = CurrentCypher.TextColor;

            if (_isEncrypt)
                rtbResult.Text = CurrentCypher.Encrypt(text, key);
            else
                rtbResult.Text = CurrentCypher.Decrypt(text, key);
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            string text = rtbOpenText.Text;
            string key = tbKey.Text;

            bool isTextEmpty = string.IsNullOrEmpty(text);
            bool isKeyEmpty = string.IsNullOrEmpty(key);

            if(isTextEmpty && isKeyEmpty)
            {
                btnEncrypt.Enabled = false;
                btnDecrypt.Enabled = false;

                lblResult.Text = "Результат:";
                lblResult.ForeColor = CurrentCypher.TextColor;
                return;
            }

            if (!CurrentCypher.TryValidate(text, key, _isEncrypt, out var exc))
            {
                try
                {
                    throw exc;
                }
                catch (TextException te)
                {
                    rtbOpenText.ForeColor = Color.Red;
                }
                catch (KeyLengthException kle)
                {
                    tbKey.ForeColor = Color.Red;
                }
                catch (KeyValueException kve)
                {
                    tbKey.ForeColor = Color.Red;
                }
                catch (Exception ex)
                {
                    rtbOpenText.ForeColor = Color.Red;
                    tbKey.ForeColor = Color.Red;
                }
                finally
                {
                    lblResult.Text = exc.Message;
                    lblResult.ForeColor = Color.Red;
                    btnEncrypt.Enabled = false;
                    btnDecrypt.Enabled = false;
                }
            }
            else
            {
                // TODO: поправить цвета, когда из ошибочной валидации перекрасились цвета в красный. тут их сбросить в нормальные цвета.
                lblResult.Text = "Результат:";
                lblResult.ForeColor = CurrentCypher.TextColor;

                rtbOpenText.ForeColor = CurrentCypher.TextColor;
                tbKey.ForeColor = CurrentCypher.TextColor;

                btnEncrypt.Enabled = true;
                btnDecrypt.Enabled = true;
                _isEncrypt = true;
            }            
        }
    }
}
