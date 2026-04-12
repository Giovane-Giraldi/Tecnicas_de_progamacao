Module Modulo

    Public diretorio As String
    Public db As New ADODB.Connection
    Public rs As New ADODB.Recordset
    Public sql As String

    Sub Conecta_banco()
        Try
            db = CreateObject("ADODB.Connection")
            db.Open("Provider=SQLOLEDB;Data Source=LAB5-08;Initial Catalog=Livraria;Trusted_Connection=yes;")
        Catch ex As Exception
            MsgBox("Erro ao conectar: " & ex.Message)
        End Try
    End Sub

    Sub Carregar_dados()
        Try
            If db.State = 0 Then Conecta_banco()

            sql = "SELECT * FROM tb_produtos ORDER BY descricao ASC"
            rs = db.Execute(sql)

            With Form2.dgv_dados
                .Rows.Clear()

                Do While Not rs.EOF

                    Dim custo As Double = Val(rs.Fields("precoCusto").Value & "")
                    Dim venda As Double = Val(rs.Fields("precoVenda").Value & "")
                    Dim margem As String = "0,00%"

                    If venda > 0 Then
                        margem = FormatNumber(((venda - custo) / venda) * 100, 2) & "%"
                    End If

                    .Rows.Add(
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

            End With

        Catch ex As Exception
            MsgBox("Erro ao carregar dados: " & ex.Message)
        End Try
    End Sub

    Sub Limpar_cadastro()
        With Form1
            .txt_descricao.Clear()
            .txt_categoria.Clear()
            .txt_quantidade.Clear()
            .txt_marca.Clear()
            .txt_custo.Clear()
            .txt_venda.Clear()
            .cmb_data_lote.Value = Now
            Try
                .img_foto.Load(Application.StartupPath & "\fotos\adicionar_livro.png")
            Catch
            End Try

        End With
    End Sub

End Module
