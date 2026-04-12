Public Class Form2

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Conecta_banco()

        cmb_campo.Items.Add("DESCRIÇÃO")
        cmb_campo.Items.Add("CATEGORIA")
        cmb_campo.Items.Add("MARCA")
        cmb_campo.SelectedIndex = 0

        Carregar_dados()
    End Sub

    Private Sub CadastroDeLivroToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CadastroDeLivroToolStripMenuItem.Click
        Form1.ShowDialog()
        Carregar_dados()
    End Sub

    Private Sub txt_buscar_TextChanged(sender As Object, e As EventArgs) Handles txt_buscar.TextChanged
        Try
            Dim campo As String = "descricao"

            Select Case cmb_campo.Text
                Case "DESCRIÇÃO" : campo = "descricao"
                Case "CATEGORIA" : campo = "categoria"
                Case "MARCA" : campo = "marca"
            End Select

            sql = "SELECT * FROM tb_produtos WHERE " & campo & " LIKE '" & txt_buscar.Text & "%'"
            If db.State = 0 Then Conecta_banco()
            rs = db.Execute(sql)

            dgv_dados.Rows.Clear()

            Do While Not rs.EOF

                Dim custo As Double = Val(rs.Fields("precoCusto").Value & "")
                Dim venda As Double = Val(rs.Fields("precoVenda").Value & "")
                Dim margem As String = "0,00%"

                If venda > 0 Then
                    margem = FormatNumber(((venda - custo) / venda) * 100, 2) & "%"
                End If

                dgv_dados.Rows.Add(
                    rs.Fields("id_produto").Value,
                    rs.Fields("descricao").Value,
                    rs.Fields("categoria").Value,
                    rs.Fields("quantidade").Value,
                    rs.Fields("marca").Value,
                    FormatCurrency(venda),
                    rs.Fields("dataLote").Value,
                    Nothing,
                    Nothing
                )

                rs.MoveNext()
            Loop

        Catch ex As Exception
            Debug.Print(ex.Message)
        End Try
    End Sub

End Class
