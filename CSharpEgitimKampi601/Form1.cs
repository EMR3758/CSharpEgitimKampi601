// Customer entity sınıfını kullanabilmek için
using CSharpEgitimKampi601.Entities;

// MongoDB işlemlerini yaptığımız servis sınıfı
using CSharpEgitimKampi601.Services;

// Temel C# kütüphaneleri
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CSharpEgitimKampi601
{
    // Form1 bir Windows Form'dur
    public partial class Form1 : Form
    {
        // Form ilk açıldığında çalışır
        public Form1()
        {
            // Form üzerindeki tüm kontrolleri (buton, textbox vb.) yükler
            InitializeComponent();
        }

        // MongoDB işlemlerini yapmak için CustomerOperations nesnesi oluşturduk
        CustomerOperations customerOperations = new CustomerOperations();

        // =========================
        // MÜŞTERİ EKLE BUTONU
        // =========================
        private void btnCustomerCreate_Click(object sender, EventArgs e)
        {
            // TextBox'lardan alınan verilerle yeni bir Customer nesnesi oluşturulur
            var customer = new Customer()
            {
                // Müşteri adı textbox'tan alınır
                CustomerName = txtCustomerName.Text,

                // Müşteri soyadı textbox'tan alınır
                CustomerSurname = txtCustomerSurname.Text,

                // Bakiye string geldiği için decimal'e çevrilir
                CustomerBalance = decimal.Parse(txtCustomerBalance.Text),

                // Şehir bilgisi
                CustomerCity = txtCustomerCity.Text,

                // Alışveriş sayısı string → int
                CustomerShoppingCount = int.Parse(txtShoppingCount.Text)
            };

            // MongoDB'ye müşteri ekleme işlemi
            customerOperations.AddCustomer(customer);

            // Kullanıcıya bilgi mesajı
            MessageBox.Show(
                "Ekleme işlemi başarılı!",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // =========================
        // TÜM MÜŞTERİLERİ LİSTELE
        // =========================
        private void btnList_Click(object sender, EventArgs e)
        {
            // MongoDB'den tüm müşteriler alınır
            List<Customer> customers = customerOperations.GetAllCustomer();

            // DataGridView'e liste bağlanır
            dataGridView2.DataSource = customers;
        }

        // =========================
        // MÜŞTERİ SİL
        // =========================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Silinecek müşterinin ID'si textbox'tan alınır
            string customerId = txtCustomerId.Text;

            // MongoDB'den müşteri silinir
            customerOperations.DeleteCustomer(customerId);

            // Bilgi mesajı
            MessageBox.Show("Müşteri başarılı bir şekilde silindi!");
        }

        // =========================
        // MÜŞTERİ GÜNCELLE
        // =========================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Güncellenecek müşterinin ID'si
            string id = txtCustomerId.Text;

            // Güncel bilgilerle yeni Customer nesnesi oluşturulur
            var updateCustomer = new Customer()
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text,
                CustomerSurname = txtCustomerSurname.Text,
                CustomerCity = txtCustomerCity.Text,
                CustomerBalance = decimal.Parse(txtCustomerBalance.Text),
                CustomerShoppingCount = int.Parse(txtShoppingCount.Text)
            };

            // MongoDB'de güncelleme işlemi yapılır
            customerOperations.UpdateCustomer(updateCustomer);

            // Bilgi mesajı
            MessageBox.Show("Müşteri başarılı bir şekilde güncellendi!");
        }

        // =========================
        // ID'YE GÖRE MÜŞTERİ GETİR
        // =========================
        private void btnGetById_Click(object sender, EventArgs e)
        {
            // ID textbox'tan alınır
            string id = txtCustomerId.Text;

            // MongoDB'den tek müşteri getirilir
            Customer customer = customerOperations.GetCustomerById(id);

            // DataGridView liste istediği için tek elemanlı listeye çevrilir
            dataGridView2.DataSource = new List<Customer> { customer };
        }
    }
}
