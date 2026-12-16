using Microsoft.Data.SqlClient;

namespace Week3_Prototype;

public class Form1 : Form
{
    private readonly TextBox txtName = new();
    private readonly Button btnAdd = new();
    private readonly Button btnRemove = new();
    private readonly ListBox lstQueue = new();
    private readonly Label lblStatus = new();

    private readonly TextBox txtPriority = new();
    private readonly Button btnUpdate = new();
    private readonly CustomerRepository repo = new(
        Environment.GetEnvironmentVariable("LAB_DB")
        ?? @"Server=(localdb)\MSSQLLocalDB;Database=Week4Lab;Integrated Security=true;TrustServerCertificate=true");

    public Form1()
    {
        Text = "Queue Management System";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(560, 470);
        MinimumSize = new Size(500, 420);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        var lblTitle = new Label
        {
            Name = "lblTitle",
            Text = "Queue Management System",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(28, 22)
        };

        var lblName = new Label
        {
            Name = "lblName",
            Text = "Customer name",
            AutoSize = true,
            Location = new Point(30, 82)
        };

        txtName.Name = "txtName";
        txtName.Location = new Point(30, 108);
        txtName.Size = new Size(200, 30);
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtName.TabIndex = 0;

        var lblPriority = new Label
        {
            Name = "lblPriority",
            Text = "Priority (1-4)",
            AutoSize = true,
            Location = new Point(236, 82),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        txtPriority.Name = "txtPriority";
        txtPriority.Location = new Point(240, 108);
        txtPriority.Size = new Size(90, 30);
        txtPriority.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtPriority.TabIndex = 1;

        btnAdd.Name = "btnAdd";
        btnAdd.Text = "Add Customer";
        btnAdd.Location = new Point(345, 106);
        btnAdd.Size = new Size(155, 34);
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.TabIndex = 1;
        btnAdd.Click += btnAdd_Click;

        var lblQueue = new Label
        {
            Name = "lblQueue",
            Text = "Customer queue",
            AutoSize = true,
            Location = new Point(30, 165)
        };

        lstQueue.Name = "lstQueue";
        lstQueue.Location = new Point(30, 192);
        lstQueue.Size = new Size(470, 150);
        lstQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstQueue.TabIndex = 2;

        btnRemove.Name = "btnRemove";
        btnRemove.Text = "Delete Selected";
        btnRemove.Location = new Point(30, 358);
        btnRemove.Size = new Size(170, 36);
        btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRemove.TabIndex = 3;
        btnRemove.Click += btnRemove_Click;

        lblStatus.Name = "lblStatus";
        lblStatus.Text = "Status: Ready";
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(30, 405);
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        btnUpdate.Name = "btnUpdate";
        btnUpdate.Text = "Update Selected";
        btnUpdate.Location = new Point(215, 358);
        btnUpdate.Size = new Size(170, 36);
        btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnUpdate.Click += btnUpdate_Click;

        lstQueue.SelectedIndexChanged += (_, _) =>
        {
            if (lstQueue.SelectedItem is Customer c)
            {
                txtName.Text = c.FullName;
                txtPriority.Text = c.Priority.ToString();
            }
        };
        Load += (_, _) => Run(() => { repo.Initialize(); LoadQueue(); });

        Controls.AddRange(new Control[]
        {
            lblTitle, lblName, txtName, lblPriority, txtPriority, btnAdd, lblQueue, lstQueue, btnRemove, btnUpdate, lblStatus
        });
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryReadInput(out string name, out int priority)) return;
        Run(() =>
        {
            int rows = repo.Add(name, priority);
            Finish(rows, "added");
        });
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is not Customer selected)
        {
            Warn("Please select a customer to update.");
            return;
        }
        if (!TryReadInput(out string name, out int priority)) return;
        Run(() => Finish(repo.Update(selected.Id, name, priority), "updated"));
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is not Customer selected)
        {
            Warn("Please select a customer from the queue first.");
            return;
        }
        var answer = MessageBox.Show($"Are you sure you want to delete {selected.FullName}?",
            "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer == DialogResult.Yes)
            Run(() => Finish(repo.Delete(selected.Id), "deleted"));
        else
            lblStatus.Text = "Status: Deletion cancelled.";
    }

    private bool TryReadInput(out string name, out int priority)
    {
        name = txtName.Text.Trim();
        priority = 0;
        if (name.Length == 0 || name.Length > 100)
        {
            Warn("Customer name is required (max 100 characters).");
            txtName.Focus();
            return false;
        }
        if (!int.TryParse(txtPriority.Text.Trim(), out priority) || priority < 1 || priority > 4)
        {
            Warn("Priority must be a whole number from 1 to 4.");
            txtPriority.Focus();
            return false;
        }
        return true;
    }

    private void LoadQueue()
    {
        lstQueue.Items.Clear();
        foreach (var customer in repo.GetAll()) lstQueue.Items.Add(customer);
    }

    private void Finish(int rows, string action)
    {
        LoadQueue();
        txtName.Clear();
        txtPriority.Clear();
        txtName.Focus();
        lblStatus.Text = rows == 1
            ? $"Status: Customer {action}."
            : "Status: Record not found. Nothing changed.";
    }

    private void Warn(string message)
    {
        lblStatus.Text = $"Status: {message}";
        MessageBox.Show(message, "Check Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void Run(Action work)
    {
        try { work(); }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or ArgumentException)
        {
            Warn("Database operation failed. Check that SQL Server is running and try again.");
        }
    }
}
