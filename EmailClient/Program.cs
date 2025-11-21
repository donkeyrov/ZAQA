using System;
using System.Net;
using System.Configuration;
using System.Net.Mail;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;

StreamWriter sw = new StreamWriter("log.txt", true);
StreamWriter sw2 = new StreamWriter("errorlog.txt", true);

try
{
    string host = ConfigurationManager.AppSettings["Host"];
    string email = ConfigurationManager.AppSettings["Email"];
    string pwd = ConfigurationManager.AppSettings["Pwd"];
    string port = ConfigurationManager.AppSettings["Port"];

    if (string.IsNullOrEmpty(port))
        port = "587";

        
    // Create an SmtpClient object
    SmtpClient smtpClient = new SmtpClient(host, int.Parse(port)); // Replace with your SMTP server and port

    // Configure SMTP client credentials and settings
    smtpClient.Credentials = new NetworkCredential(email, pwd); // Your email and password
    smtpClient.EnableSsl = true; // Enable SSL for secure connection


    //pull records from database
    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    conn.Open();
    SqlCommand cmd = new SqlCommand("select * from Mails where [Read]='0'", conn);
    SqlDataReader reader = cmd.ExecuteReader();
    
    while (reader.Read())
    {
        sw2.WriteLine(DateTime.Now.ToString() + " - 2 ");
        string mailId = reader["MailId"].ToString();
        string toEmail = reader["ReceiverEmailAddress"].ToString();
        string subject = reader["Subject"].ToString();
        string body = reader["Message"].ToString();
        
        sw2.WriteLine(DateTime.Now.ToString() + $" - {toEmail} ");

        // Create a new MailMessage object
        MailMessage mail = new MailMessage();
        // Set sender and recipient addresses
        mail.From = new MailAddress(email); // Your email address
        mail.To.Add(toEmail); // Recipient's email address       

        // Set email subject and body
        mail.Subject = subject;
        mail.Body = body;
        mail.IsBodyHtml = true; // Set to true if sending HTML content

        try
        {
            // Send the email
            smtpClient.Send(mail);
            string msg = $"Email sent successfully for {toEmail}!";
            sw.WriteLine(DateTime.Now.ToString() + " - " + msg);

            // Mark email as read
            SqlCommand updateCmd = new SqlCommand("update Mails set [Read]='1' where MailId=@Id", conn);
            updateCmd.Parameters.AddWithValue("@Id", mailId);
            updateCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            sw2.WriteLine(DateTime.Now.ToString() + $" - Email:{toEmail} - " + ex.Message);
        }

    }
    conn.Close();    
    
}
catch (Exception ex)
{
    sw2.WriteLine(DateTime.Now.ToString() + " - " + ex.Message);
}

sw.Close();
sw2.Close();