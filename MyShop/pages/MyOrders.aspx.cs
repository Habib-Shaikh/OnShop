using iTextSharp.text;
using iTextSharp.text.pdf;
using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace MyShop.pages
{
    public partial class MyOrders : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        #endregion

        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            username = SessionManager.Username;
            if (!IsPostBack)
            {

                
                LoadOrders();
            }

        }

        DataTable dtOrders;

        private void LoadOrders()
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_FETCH_ORDERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", Session["Username"].ToString());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dtOrders = new DataTable();
                    da.Fill(dtOrders);

                    ViewState["Orders"] = dtOrders;

                    DataView dv = new DataView(dtOrders);

                    DataTable distinctOrders =
                        dv.ToTable(true, "OrderKey", "TrackingNumber", "PlacedOn", "Status");

                    rptOrders.DataSource = distinctOrders;
                    rptOrders.DataBind();
                }
            }
        }

        protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;

                int orderKey = Convert.ToInt32(row["OrderKey"]);

                DataTable dt = (DataTable)ViewState["Orders"];

                DataView dv = new DataView(dt);
                dv.RowFilter = "OrderKey=" + orderKey;

                Repeater rptProducts =
                    (Repeater)e.Item.FindControl("rptProducts");

                rptProducts.DataSource = dv;
                rptProducts.DataBind();
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Parse both OrderKey and ProductKey from CommandArgument
            string[] args = btn.CommandArgument.Split('|');

            if (args.Length == 3)
            {
                int orderKey = Convert.ToInt32(args[0]);
                int productKey = Convert.ToInt32(args[1]);
                int userKey = Convert.ToInt32(args[2]);
                List<Models.Profile> lstProfiles = ManageUserDetails.GetUserDetails(userKey);

                GenerateOrderPDF(orderKey, productKey, userKey, lstProfiles);
            }
        }
        private void GenerateOrderPDF(int orderKey, int productKey, int userKey, List<Models.Profile> lstProfiles)
        {
            DataTable dt = GetOrderDetails(orderKey, productKey);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 20, 20, 20, 20);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                // Title
                iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                Paragraph title = new Paragraph("Order Invoice", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                doc.Add(new Paragraph("\n"));

                Models.Profile profile = lstProfiles != null && lstProfiles.Count > 0
                         ? lstProfiles[0]
                         : null;
                // Customer Details Section
                if (profile != null)
                {
                    iTextSharp.text.Font sectionFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                    doc.Add(new Paragraph("Customer Details", sectionFont));
                    doc.Add(new Paragraph("\n"));

                    PdfPTable customerTable = new PdfPTable(2);
                    customerTable.WidthPercentage = 100;

                    AddCell(customerTable, "Name");
                    AddCell(customerTable, profile.FirstName + " " + profile.LastName);

                    AddCell(customerTable, "Email");
                    AddCell(customerTable, profile.EmailId);

                    AddCell(customerTable, "Contact");
                    AddCell(customerTable, profile.ContactNo);

                    AddCell(customerTable, "Address");
                    AddCell(customerTable,
                        profile.Address1 + ", " +
                        profile.Address2 + ", " +
                        profile.City + ", " +
                        profile.State + " - " +
                        profile.Pincode + ", " +
                        profile.Country
                    );

                    doc.Add(customerTable);
                    doc.Add(new Paragraph("\n"));
                }


                // Order Info Table
               

                PdfPTable orderTable = new PdfPTable(2);
                orderTable.WidthPercentage = 100;

                AddCell(orderTable, "Order Key");
                AddCell(orderTable, row["OrderKey"].ToString());

                AddCell(orderTable, "Tracking Number");
                AddCell(orderTable, row["TrackingNumber"].ToString());

                AddCell(orderTable, "Order Date");
                AddCell(orderTable, Convert.ToDateTime(row["PlacedOn"]).ToString("dd-MM-yyyy"));

                AddCell(orderTable, "Delivery Date");
                AddCell(orderTable, Convert.ToDateTime(row["DeliveryDate"]).ToString("dd-MM-yyyy"));

                AddCell(orderTable, "Payment Method");
                AddCell(orderTable, row["PaymentMethod"].ToString());

                AddCell(orderTable, "Order Status");
                AddCell(orderTable, row["Status"].ToString());

                doc.Add(orderTable);

                doc.Add(new Paragraph("\n"));

                // Product Table
                PdfPTable productTable = new PdfPTable(4);
                productTable.WidthPercentage = 100;

                AddHeaderCell(productTable, "Product");
                AddHeaderCell(productTable, "Price");
                AddHeaderCell(productTable, "Quantity");
                AddHeaderCell(productTable, "Total");

                decimal price = Convert.ToDecimal(row["ProductPrice"]);
                int qty = Convert.ToInt32(row["Quantity"]);

                AddCell(productTable, row["ProductName"].ToString());
                AddCell(productTable, price.ToString("N2"));
                AddCell(productTable, qty.ToString());
                AddCell(productTable, (price * qty).ToString("N2"));

                doc.Add(productTable);

                doc.Add(new Paragraph("\n"));

                // Amount Summary
                PdfPTable amountTable = new PdfPTable(2);
                amountTable.WidthPercentage = 50;
                amountTable.HorizontalAlignment = Element.ALIGN_RIGHT;

                AddCell(amountTable, "MRP Amount");
                AddCell(amountTable, row["MrpAmount"].ToString());

                AddCell(amountTable, "Discount");
                AddCell(amountTable, row["DiscountAmount"].ToString());

                AddCell(amountTable, "Tax");
                AddCell(amountTable, row["TaxAmount"].ToString());

                AddCell(amountTable, "Platform Fee");
                AddCell(amountTable, row["PlatformFee"].ToString());

                AddCell(amountTable, "Handling Fee");
                AddCell(amountTable, row["HandlingFee"].ToString());

                AddCell(amountTable, "Total Amount");
                AddCell(amountTable, row["TotalAmount"].ToString());

                doc.Add(amountTable);

                doc.Close();

                // Download PDF
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=Order_" + orderKey + ".pdf");
                Response.BinaryWrite(ms.ToArray());
                Response.End();
            }
        }

        private DataTable GetOrderDetails(int orderKey, int productKey)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(_dbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("USP_FETCH_ORDER_DETAILS", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@OrderKey", orderKey);
                        cmd.Parameters.AddWithValue("@ProductKey", productKey);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
            }

            return dt;
        }

        private void AddCell(PdfPTable table, string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text));
            cell.Padding = 5;
            table.AddCell(cell);
        }


        private void AddHeaderCell(PdfPTable table, string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, FontFactory.GetFont(FontFactory.HELVETICA_BOLD)));
            cell.BackgroundColor = BaseColor.LIGHT_GRAY;
            cell.Padding = 5;
            table.AddCell(cell);
        }




    }
}