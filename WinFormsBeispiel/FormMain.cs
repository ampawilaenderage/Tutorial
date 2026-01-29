
using SimpleAnimals.Animals;

namespace WinFormsBeispiel
{
    public partial class FormMain : Form
    {
        public event EventHandler OnDataLoaded;
        public event EventHandler<string> OnAfterTakeOverName;

        public FormMain()
        {
            InitializeComponent();
            this.init();
        }

        /// <summary>
        /// initialize own things.
        /// </summary>
        private void init()
        {
            this.registerCallbacks(true);
        }

        /// <summary>
        /// register / unregister own callbacks
        /// </summary>
        /// <param name="register"></param>
        private void registerCallbacks(bool register = true)
        {
            if (register)
            {
                this.OnDataLoaded += this.reactOnDataLoaded;
                this.OnAfterTakeOverName += this.FormMain_OnAfterTakeOverName;
            }
            else
            {
                this.OnDataLoaded -= this.reactOnDataLoaded;
                this.OnAfterTakeOverName -= this.FormMain_OnAfterTakeOverName;
            }
        }

        private void FormMain_OnAfterTakeOverName(object? sender, string name)
        {
            this.Text = name;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.okClicked();
        }

        private void FormMain_Click(object sender, EventArgs e)
        {
            this.fireDataLoadedEvent();
        }


        private void textBoxName_KeyUp(object sender, KeyEventArgs e)
        {
            this.handleKeyUp(e);
        }



        //////////////////////////////////////////////////////////////////////////////////////////
        ///

        /// <summary>
        /// when
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void reactOnDataLoaded(object? sender, EventArgs e)
        {
            this.BackColor = Color.Green;
        }
        /// <summary>
        /// ok clicked :)
        /// </summary>
        private void okClicked()
        {
            this.Close();
        }
        /// <summary>
        /// fire data loaded event
        /// </summary>
        private void fireDataLoadedEvent()
        {
            this.OnDataLoaded?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// key up handling
        /// </summary>
        /// <param name="e"></param>
        private void handleKeyUp(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Tab:
                case Keys.Enter:
                {
                    this.takeOverName();
                    break;
                }
            }
        }

        /// <summary>
        /// console control
        /// </summary>
        /// <param name="append"></param>
        /// <param name="name"></param>
        private void sayHelloOnConsole(bool append = true, string? name = null)
        {
            var val = $"Hallo, {name ?? this.textBoxName.Text}";
            var txtBox = this.textBoxConsole;
            var nl = Environment.NewLine;

            if (append)
            {
                txtBox.Text += nl + val;
            }
            else
            {
                txtBox.Text = val;
            }
            txtBox.SelectionLength = 0;
        }

        private void textBoxName_Leave(object sender, EventArgs e)
        {
            this.takeOverName();
        }

        private void takeOverName()
        {
            this.sayHelloOnConsole();
            this.OnAfterTakeOverName?.Invoke(this, this.textBoxName.Text);
        }

        private void FormMain_Shown(object sender, EventArgs e)
        {
            this.textBoxName.Focus();
        }
    }
}
