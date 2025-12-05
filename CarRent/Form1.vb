Imports System.Data.SqlClient
Public Class Form1

    Private conn As SqlConnection
    Private Sub Connect()
        conn = New SqlConnection("server=localhost; userid=root; password=; database=carrent_db; Convert Zero Datetime=True")
    End Sub

    Private Sub FormCarRental_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Using da As New SqlDataAdapter("SELECT * FROM car_rent_tb WHERE is_deleted = 0", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvRentals.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    ' ---------------------------------------------------------
    ' ADD RECORD
    ' ---------------------------------------------------------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If String.IsNullOrWhiteSpace(txtCarModel.Text) OrElse
           String.IsNullOrWhiteSpace(txtRenterName.Text) Then

            MessageBox.Show("Please fill in Car Model and Renter Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            conn.Open()
            Dim sql As String =
                "INSERT INTO car_rent_tb (car_model, renter_name, start_date, end_date, is_deleted) 
                 VALUES (@carModel, @renterName, @startDate, @endDate, 0)"

            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@carModel", txtCarModel.Text.Trim())
                cmd.Parameters.AddWithValue("@renterName", txtRenterName.Text.Trim())
                cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value)
                cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Record added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error adding record: " & ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try

    End Sub

    ' ---------------------------------------------------------
    ' LOAD FIELDS WHEN ROW IS CLICKED
    ' ---------------------------------------------------------
    Private Sub dgvRentals_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRentals.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvRentals.Rows(e.RowIndex)

        txtCarModel.Text = row.Cells("car_model").Value.ToString()
        txtRenterName.Text = row.Cells("renter_name").Value.ToString()

        If Not IsDBNull(row.Cells("start_date").Value) Then
            dtpStartDate.Value = Convert.ToDateTime(row.Cells("start_date").Value)
        End If

        If Not IsDBNull(row.Cells("end_date").Value) Then
            dtpEndDate.Value = Convert.ToDateTime(row.Cells("end_date").Value)
        End If
    End Sub

    ' ---------------------------------------------------------
    ' UPDATE RECORD
    ' ---------------------------------------------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If dgvRentals.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a record to update.")
            Return
        End If

        Dim selectedId As Integer = CInt(dgvRentals.CurrentRow.Cells("id").Value)

        Try
            conn.Open()

            Dim sql As String =
                "UPDATE car_rent_tb SET 
                     car_model=@carModel, 
                     renter_name=@renterName, 
                     start_date=@startDate, 
                     end_date=@endDate
                 WHERE id=@id"

            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@carModel", txtCarModel.Text.Trim())
                cmd.Parameters.AddWithValue("@renterName", txtRenterName.Text.Trim())
                cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value)
                cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value)
                cmd.Parameters.AddWithValue("@id", selectedId)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Record updated successfully.")

        Catch ex As Exception
            MessageBox.Show("Error updating record: " & ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try

    End Sub

    ' ---------------------------------------------------------
    ' SOFT DELETE
    ' ---------------------------------------------------------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If dgvRentals.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a record to delete.")
            Return
        End If

        Dim selectedId As Integer = CInt(dgvRentals.CurrentRow.Cells("id").Value)

        If MessageBox.Show("Are you sure you want to delete this record?",
                           "Confirm Delete", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            conn.Open()
            Dim sql As String = "UPDATE car_rent_tb SET is_deleted = 1 WHERE id = @id"

            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", selectedId)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Record deleted (soft).")

        Catch ex As Exception
            MessageBox.Show("Error deleting record: " & ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadData()
    End Sub

End Class
