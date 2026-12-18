using System;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public static class InputValidator
    {
        /// <summary>
        /// Allows only numeric digits (0-9) and Backspace control character.
        /// </summary>
        public static void AllowOnlyDigits(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Allows only numeric digits, Backspace, and a single decimal point (financial/prices).
        /// </summary>
        public static void AllowDecimalPrice(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt == null) return;

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Only allow one decimal point
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Allows only letters (both Arabic and English), spaces, and Backspace.
        /// </summary>
        public static void AllowOnlyLettersAndSpaces(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Allows only English alphanumeric characters (a-z, A-Z, 0-9) and Backspace.
        /// </summary>
        public static void AllowAlphanumericOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar))
            {
                bool isEnglishLetter = (e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'A' && e.KeyChar <= 'Z');
                bool isDigit = (e.KeyChar >= '0' && e.KeyChar <= '9');

                if (!isEnglishLetter && !isDigit)
                {
                    e.Handled = true;
                }
            }
        }

        /// <summary>
        /// Configures a TextBox to force uppercase character casing and use English alphanumeric input validation.
        /// </summary>
        public static void SetupPassportTextBox(TextBox txt)
        {
            if (txt == null) return;
            txt.MaxLength = 20;
            txt.CharacterCasing = CharacterCasing.Upper;
            txt.KeyPress += AllowAlphanumericOnly;
        }

        /// <summary>
        /// Plays system beep and shows a beautiful Arabic warning dialog in Cairo font (using MessageBox).
        /// Focuses and selects the invalid/empty control.
        /// </summary>
        public static void PlayBeepAndShowWarning(Control emptyControl, string fieldName = "")
        {
            System.Media.SystemSounds.Beep.Play();

            string message = "عذراً، يرجى ملء كافة الحقول الإلزامية أولاً!";
            if (!string.IsNullOrEmpty(fieldName))
            {
                message = $"عذراً، يرجى ملء كافة الحقول الإلزامية أولاً!\n(الحقل المطلوب: {fieldName})";
            }

            MessageBox.Show(
                message,
                "تنبيه التحقق من البيانات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading
            );

            if (emptyControl != null)
            {
                emptyControl.Focus();
                if (emptyControl is TextBox txt)
                {
                    txt.SelectAll();
                }
            }
        }
    }
}
