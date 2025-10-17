using System.Net;
using System.Net.Sockets;
using System.Text;

namespace marshrytizazya_hw_winforms_client
{
    public partial class Form1 : Form
    {
        // Порт на який будемо відправляти повідомлення (має співпадати з клієнтом)
        private readonly int port = 9050;
        // UDP клієнт для відправки повідомлень (так, сервер використовує UdpClient)
        private readonly UdpClient server;

        public Form1()
        {
            InitializeComponent();
            // Клієнт UDP для отримання повідомлень
            server = new UdpClient();
            // EnableBroadcast дозволяє відправляти повідомлення всім в локальній мережі
            // Це дозволяє не знати конкретні IP адреси клієнтів
            server.EnableBroadcast = true;

            // Додаємо всі доступні типи
            cmbType.Items.AddRange(new[] { "Новини", "Оголошення", "Технічне", "Загальне" });
            // За замовчуванням вибираємо "Новини" (перший елемент, індекс 0)   
            cmbType.SelectedIndex = 0;

            // Коли натиснуть "Відправити" - викличеться btnSend_Click
            btnSend.Click += btnSend_Click;
            // Коли натиснуть "Очистити" - викличеться btnClear_Click
            btnClear.Click += btnClear_Click;

            // Додаємо обробник натискання клавіш в текстовому полі
            txtMessage.KeyDown += txtMessage_KeyDown;
            // Додаємо початкове повідомлення в журнал
            lstLog.Items.Add("Сервер готовий до розсилки");
        }

        private void btnSend_Click(object? sender, EventArgs e)
        {
            // Викликаємо метод відправки
            SendMessage();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            // Очищаємо текстове поле
            txtMessage.Clear();
            // Повертаємо фокус на текстове поле для зручності
            txtMessage.Focus();
        }

        private void txtMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            // Якщо натиснули Ctrl + Enter
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                // Відправляємо повідомлення (швидка відправка)
                SendMessage();
                // Позначаємо що обробили подію (щоб не додавався Enter в текст)
                e.Handled = true;
            }
        }

        private void SendMessage()
        {
            // Trim() прибирає пробіли на початку і в кінці
            string messageText = txtMessage.Text.Trim();

            // Якщо текст порожній або тільки пробіли
            if (string.IsNullOrWhiteSpace(messageText))
            {
                // Показуємо попередження
                MessageBox.Show("Повідомлення не може бути порожнім!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Виходимо з методу
            }

            // Отримуємо вибраний тип з ComboBox (або "Загальне" якщо нічого не вибрано)
            string type = cmbType.SelectedItem?.ToString() ?? "Загальне";
            // Перевіряємо чи встановлений прапорець "Екстрене повідомлення"
            bool isEmergency = chkEmergency.Checked;

            // Формат: Тип|ЧиЕкстрене|Текст
            string fullMessage = $"{type}|{isEmergency}|{messageText}";

            try
            {
                // Конвертуємо текст в байти використовуючи Unicode кодування
                // Unicode підтримує кирилицю та інші мови
                byte[] data = Encoding.Unicode.GetBytes(fullMessage);

                // Створюємо кінцеву точку для broadcast (255.255.255.255)
                // Це спеціальна адреса що означає "всім в локальній мережі"
                IPEndPoint ep = new IPEndPoint(IPAddress.Broadcast, port);

                // Відправляємо дані
                server.Send(data, data.Length, ep);

                // Формуємо мітку для екстреного повідомлення
                string emergencyMark = isEmergency ? "[ЕКСТРЕНЕ] " : "";
                // Формуємо рядок для журналу з часом відправки
                string logEntry = $"{DateTime.Now:HH:mm:ss} - {emergencyMark}[{type}]: {messageText}";

                // Додаємо запис в журнал
                lstLog.Items.Add(logEntry);

                // Прокручуємо список вниз щоб було видно останній запис
                // TopIndex - індекс першого видимого елемента
                lstLog.TopIndex = lstLog.Items.Count - 1;

                // Очищаємо текстове поле для введення нового повідомлення
                txtMessage.Clear();
                // Повертаємо фокус на текстове поле
                txtMessage.Focus();

                // Скидаємо чекбокс екстреного повідомлення після відправки
                if (isEmergency)
                {
                    chkEmergency.Checked = false;
                }
            }
            catch (Exception ex)
            {
                // Якщо сталася помилка при відправці
                MessageBox.Show($"Помилка відправки: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Додаємо помилку в журнал
                lstLog.Items.Add($"ПОМИЛКА: {ex.Message}");
            }
        }

        // Викликається коли закриваємо вікно програми
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Закриваємо UDP клієнта (звільняємо ресурси)
            server?.Close();
            // Викликаємо базовий метод
            base.OnFormClosing(e);
        }
    }
}
