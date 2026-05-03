  using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalGUIProject
{
    // --- المنطق البرمجي (الموديل) ---
    public class Patient
    {
        public string Name { get; set; }
        public bool IsEmergency { get; set; }
    }

    public class HospitalSystem
    {
        public Queue<Patient> NormalQueue = new Queue<Patient>();
        public Queue<Patient> EmergencyQueue = new Queue<Patient>();

        public void AddToQueue(string name, bool isEmergency)
        {
            var p = new Patient { Name = name, IsEmergency = isEmergency };
            if (isEmergency) EmergencyQueue.Enqueue(p);
            else NormalQueue.Enqueue(p);
        }

        public Patient ServeNext()
        {
            if (EmergencyQueue.Count > 0) return EmergencyQueue.Dequeue();
            if (NormalQueue.Count > 0) return NormalQueue.Dequeue();
            return null;
        }
    }

    // --- واجهة المستخدم (GUI) ---
    public class HospitalForm : Form
    {
        private HospitalSystem system = new HospitalSystem();
        private TextBox txtPatientName;
        private Label lblStatus;

        public HospitalForm()
        {
            // إعدادات الشاشة الأساسية
            this.Text = "Hospital Management System - GUI";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // العنوان
            Label lblTitle = new Label() { Text = "نظام إدارة طوارئ المستشفى", Top = 20, Left = 50, Width = 300, Font = new Font("Arial", 14, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            
            // خانة اسم المريض
            Label lblName = new Label() { Text = "اسم المريض:", Top = 70, Left = 50 };
            txtPatientName = new TextBox() { Top = 90, Left = 50, Width = 280 };

            // أزرار الإضافة
            Button btnNormal = new Button() { Text = "إضافة مريض عادي", Top = 130, Left = 50, Width = 135, BackColor = Color.LightBlue };
            btnNormal.Click += (s, e) => AddPatient(false);

            Button btnEmergency = new Button() { Text = "طوارئ (Emergency)", Top = 130, Left = 195, Width = 135, BackColor = Color.LightCoral };
            btnEmergency.Click += (s, e) => AddPatient(true);

            // زرار الاستدعاء (Serve)
            Button btnServe = new Button() { Text = "استدعاء المريض القادم", Top = 180, Left = 50, Width = 280, Height = 40, BackColor = Color.LightGreen, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnServe.Click += (s, e) => ServeNextPatient();

            // حالة الطابور
            lblStatus = new Label() { Text = "الطابور فارغ حالياً", Top = 240, Left = 50, Width = 300, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.DarkGray };

            // إضافة العناصر للشاشة
            this.Controls.AddRange(new Control[] { lblTitle, lblName, txtPatientName, btnNormal, btnEmergency, btnServe, lblStatus });
        }

        private void AddPatient(bool isEmergency)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text)) {
                MessageBox.Show("من فضلك اكتب اسم المريض");
                return;
            }
            system.AddToQueue(txtPatientName.Text, isEmergency);
            txtPatientName.Clear();
            UpdateStatus();
        }

        private void ServeNextPatient()
        {
            var p = system.ServeNext();
            if (p != null) {
                MessageBox.Show($"جاري استدعاء المريض: {p.Name} \n النوع: {(p.IsEmergency ? "طوارئ" : "عادي")}");
            } else {
                MessageBox.Show("لا يوجد مرضى في الانتظار");
            }
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            lblStatus.Text = $"طوارئ: {system.EmergencyQueue.Count} | عادي: {system.NormalQueue.Count}";
            lblStatus.ForeColor = Color.Black;
        }
    }

    // تشغيل البرنامج
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new HospitalForm());
        }
    }
}

 
