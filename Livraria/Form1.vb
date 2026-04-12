Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Conecta_banco()

    End Sub

    Private Sub img_foto_Click(sender As Object, e As EventArgs) Handles img_foto.Click
        Try
            With OpenFileDialog1
                .Title = "Selecione uma Foto"
                .ShowDialog()

                If .FileName <> "" Then
                    diretorio = .FileName
                    img_foto.Load(diretorio)
                End If
            End With
        Catch ex As Exception
            MsgBox("Erro ao carregar imagem")
        End Try
    End Sub

    Private Sub btn_gravar_Click(sender As Object, e As EventArgs) Handles btn_gravar.Click
        Try
            If txt_descricao.Text = "" Then
                MsgBox("Digite a descrição!")
                Exit Sub
            End If

            If Not IsNumeric(txt_quantidade.Text) Then
                MsgBox("Quantidade inválida!")
                Exit Sub
            End If

            Dim data_sql As String = cmb_data_lote.Value.ToString("yyyy-MM-dd")

            sql = "INSERT INTO tb_produtos (descricao, dataLote, categoria, quantidade, marca, precoCusto, precoVenda, foto) VALUES (" &
                  "'" & txt_descricao.Text & "', " &
                  "'" & data_sql & "', " &
                  "'" & txt_categoria.Text & "', " &
                  txt_quantidade.Text & ", " &
                  "'" & txt_marca.Text & "', " &
                  txt_custo.Text.Replace(",", ".") & ", " &
                  txt_venda.Text.Replace(",", ".") & ", " &
                  "'" & diretorio & "')"
            If db.State = 0 Then Conecta_banco()
            db.Execute(sql)

            MsgBox("Produto cadastrado!")

            Limpar_cadastro()
            Form2.ShowDialog()
            Me.Close()

        Catch ex As Exception
            MsgBox("Erro: " & ex.Message)
        End Try
    End Sub

End Class
