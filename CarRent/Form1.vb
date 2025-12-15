Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Data.SqlClient
Public Class Form1

    Private conn As MySqlConnection
    Private Sub Connect()
        conn = New MySqlConnection("server=localhost;user id=root;password=root;database=car_rent;")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Using da As New MySqlDataAdapter("SELECT * FROM car_rent.car_rent", conn)
                Dim dt As New DataTable
                da.Fill(dt)
                dgvRentals.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadData()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            conn.Open()

            If dgvRentals.CurrentRow Is Nothing Then
                Dim sql As String =
                    "INSERT INTO car_rent.car_rent 
                    (car_model, renter_name, start_date, end_date)
                    VALUES (@carModel, @renterName, @startDate, @endDate)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@carModel", txtCarModel.Text)
                    cmd.Parameters.AddWithValue("@renterName", txtRenterName.Text)
                    cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value)
                    cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                Dim id As Integer = CInt(dgvRentals.CurrentRow.Cells("id").Value)

                Dim sql As String =
                    "UPDATE car_rent.car_rent SET
                     car_model=@carModel,
                     renter_name=@renterName,
                     start_date=@startDate,
                     end_date=@endDate
                     WHERE id=@id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@carModel", txtCarModel.Text)
                    cmd.Parameters.AddWithValue("@renterName", txtRenterName.Text)
                    cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value)
                    cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvRentals.CurrentRow Is Nothing Then Exit Sub

        Try
            conn.Open()

            Dim id As Integer = CInt(dgvRentals.CurrentRow.Cells("id").Value)

            Using cmd As New MySqlCommand(
                "DELETE FROM car_rent.car_rent WHERE id=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try
    End Sub

    Private Sub dgvRentals_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRentals.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row = dgvRentals.Rows(e.RowIndex)

        txtCarModel.Text = row.Cells("car_model").Value.ToString
        txtRenterName.Text = row.Cells("renter_name").Value.ToString
        dtpStartDate.Value = CDate(row.Cells("start_date").Value)
        dtpEndDate.Value = CDate(row.Cells("end_date").Value)
    End Sub

End Class
