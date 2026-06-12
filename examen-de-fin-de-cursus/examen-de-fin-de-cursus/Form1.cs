using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen_de_fin_de_cursus
{
    public partial class Form1 : Form
    {
        private InvoiceManager _manager;
        private BindingSource _bindingSource;

        public Form1()
        {
            InitializeComponent();
            _manager = new InvoiceManager();
            _bindingSource = new BindingSource();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            _bindingSource.DataSource = null;
            _bindingSource.DataSource = _manager.Invoices;
            dgvInvoices.DataSource = _bindingSource;
        }

        private void ClearFields()
        {
            txtNumber.Clear();
            dtpDate.Value = DateTime.Now;
            txtAmount.Clear();
            cmbCurrency.SelectedIndex = -1;
            dtpDeadline.Value = DateTime.Now.AddDays(30);
            cmbMethod.SelectedIndex = -1;
            txtObservation.Clear();
            txtNumber.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNumber.Text))
                {
                    MessageBox.Show("Le numéro de facture est obligatoire.");
                    return;
                }

                if (_manager.Invoices.Any(i => i.Number == txtNumber.Text))
                {
                    MessageBox.Show("Une facture avec ce numéro existe déjà.");
                    return;
                }

                decimal amount;
                if (!decimal.TryParse(txtAmount.Text, out amount))
                {
                    MessageBox.Show("Veuillez saisir un montant valide.");
                    return;
                }

                Invoice invoice = new Invoice
                {
                    Number = txtNumber.Text,
                    Date = dtpDate.Value,
                    Amount = amount,
                    Currency = cmbCurrency.Text,
                    PaymentDeadline = dtpDeadline.Value,
                    PaymentMethod = cmbMethod.Text,
                    Observation = txtObservation.Text
                };

                _manager.Add(invoice);
                RefreshGrid();
                ClearFields();
                MessageBox.Show("Facture ajoutée avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvInvoices.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner une facture à modifier.");
                    return;
                }

                string oldNumber = dgvInvoices.SelectedRows[0].Cells["Number"].Value.ToString();
                
                decimal amount;
                if (!decimal.TryParse(txtAmount.Text, out amount))
                {
                    MessageBox.Show("Veuillez saisir un montant valide.");
                    return;
                }

                Invoice updatedInvoice = new Invoice
                {
                    Number = txtNumber.Text, // We keep the number or allow changing it (manager handles it via oldNumber)
                    Date = dtpDate.Value,
                    Amount = amount,
                    Currency = cmbCurrency.Text,
                    PaymentDeadline = dtpDeadline.Value,
                    PaymentMethod = cmbMethod.Text,
                    Observation = txtObservation.Text
                };

                _manager.Update(oldNumber, updatedInvoice);
                RefreshGrid();
                MessageBox.Show("Facture modifiée avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvInvoices.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner une facture à supprimer.");
                    return;
                }

                string number = dgvInvoices.SelectedRows[0].Cells["Number"].Value.ToString();
                var result = MessageBox.Show($"Voulez-vous vraiment supprimer la facture {number} ?", "Confirmation", MessageBoxButtons.YesNo);
                
                if (result == DialogResult.Yes)
                {
                    _manager.Delete(number);
                    RefreshGrid();
                    ClearFields();
                    MessageBox.Show("Facture supprimée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInvoices.Rows[e.RowIndex];
                txtNumber.Text = row.Cells["Number"].Value?.ToString();
                dtpDate.Value = (DateTime)(row.Cells["Date"].Value ?? DateTime.Now);
                txtAmount.Text = row.Cells["Amount"].Value?.ToString();
                cmbCurrency.Text = row.Cells["Currency"].Value?.ToString();
                dtpDeadline.Value = (DateTime)(row.Cells["PaymentDeadline"].Value ?? DateTime.Now);
                cmbMethod.Text = row.Cells["PaymentMethod"].Value?.ToString();
                txtObservation.Text = row.Cells["Observation"].Value?.ToString();
                
                // Optionnel: Empêcher la modification du numéro si c'est la clé primaire
                // txtNumber.Enabled = false;
            }
        }
    }
}
