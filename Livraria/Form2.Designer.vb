﻿<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2

    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.LivrosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CadastroDeLivroToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultaDeLivroToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.dgv_dados = New System.Windows.Forms.DataGridView()
        Me.id_produto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_descricao = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_categoria = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_quantidade = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_marca = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_precoVenda = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_dataLote = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Coluna5 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Coluna6 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btn_gravar = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.txt_buscar = New System.Windows.Forms.ToolStripTextBox()
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel()
        Me.cmb_campo = New System.Windows.Forms.ToolStripComboBox()
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.dgv_dados, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LivrosToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(970, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'LivrosToolStripMenuItem
        '
        Me.LivrosToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CadastroDeLivroToolStripMenuItem, Me.ConsultaDeLivroToolStripMenuItem})
        Me.LivrosToolStripMenuItem.Name = "LivrosToolStripMenuItem"
        Me.LivrosToolStripMenuItem.Size = New System.Drawing.Size(100, 20)
        Me.LivrosToolStripMenuItem.Text = "Gerenciamento"
        '
        'CadastroDeLivroToolStripMenuItem
        '
        Me.CadastroDeLivroToolStripMenuItem.Name = "CadastroDeLivroToolStripMenuItem"
        Me.CadastroDeLivroToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.CadastroDeLivroToolStripMenuItem.Text = "Cadastro de livro"
        '
        'ConsultaDeLivroToolStripMenuItem
        '
        Me.ConsultaDeLivroToolStripMenuItem.Name = "ConsultaDeLivroToolStripMenuItem"
        Me.ConsultaDeLivroToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ConsultaDeLivroToolStripMenuItem.Text = "Consulta de livro"
        '
        'dgv_dados
        '
        Me.dgv_dados.AllowUserToAddRows = False
        Me.dgv_dados.AllowUserToDeleteRows = False
        Me.dgv_dados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_dados.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_produto, Me.txt_descricao, Me.txt_categoria, Me.txt_quantidade, Me.txt_marca, Me.txt_precoVenda, Me.txt_dataLote, Me.Coluna5, Me.Coluna6})
        Me.dgv_dados.Location = New System.Drawing.Point(12, 141)
        Me.dgv_dados.Name = "dgv_dados"
        Me.dgv_dados.ReadOnly = True
        Me.dgv_dados.Size = New System.Drawing.Size(946, 234)
        Me.dgv_dados.TabIndex = 28
        '
        'id_produto
        '
        Me.id_produto.HeaderText = "ID"
        Me.id_produto.Name = "id_produto"
        Me.id_produto.ReadOnly = True
        '
        'txt_descricao
        '
        Me.txt_descricao.HeaderText = "DESCRICAO"
        Me.txt_descricao.Name = "txt_descricao"
        Me.txt_descricao.ReadOnly = True
        '
        'txt_categoria
        '
        Me.txt_categoria.HeaderText = "CATEGORIA"
        Me.txt_categoria.Name = "txt_categoria"
        Me.txt_categoria.ReadOnly = True
        '
        'txt_quantidade
        '
        Me.txt_quantidade.HeaderText = "QUANTIDADE"
        Me.txt_quantidade.Name = "txt_quantidade"
        Me.txt_quantidade.ReadOnly = True
        '
        'txt_marca
        '
        Me.txt_marca.HeaderText = "MARCA"
        Me.txt_marca.Name = "txt_marca"
        Me.txt_marca.ReadOnly = True
        '
        'txt_precoVenda
        '
        Me.txt_precoVenda.HeaderText = "PREÇO DE VENDA"
        Me.txt_precoVenda.Name = "txt_precoVenda"
        Me.txt_precoVenda.ReadOnly = True
        '
        'txt_dataLote
        '
        Me.txt_dataLote.HeaderText = "Data Lote"
        Me.txt_dataLote.Name = "txt_dataLote"
        Me.txt_dataLote.ReadOnly = True
        '
        'Coluna5
        '
        Me.Coluna5.HeaderText = "EDITAR"
        Me.Coluna5.Image = CType(resources.GetObject("Coluna5.Image"), System.Drawing.Image)
        Me.Coluna5.Name = "Coluna5"
        Me.Coluna5.ReadOnly = True
        '
        'Coluna6
        '
        Me.Coluna6.HeaderText = "EXCLUIR"
        Me.Coluna6.Name = "Coluna6"
        Me.Coluna6.ReadOnly = True
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btn_gravar, Me.ToolStripLabel1, Me.txt_buscar, Me.ToolStripLabel2, Me.cmb_campo, Me.ToolStripButton1})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 24)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(970, 25)
        Me.ToolStrip1.TabIndex = 29
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btn_gravar
        '
        Me.btn_gravar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btn_gravar.Image = CType(resources.GetObject("btn_gravar.Image"), System.Drawing.Image)
        Me.btn_gravar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btn_gravar.Name = "btn_gravar"
        Me.btn_gravar.Size = New System.Drawing.Size(23, 22)
        Me.btn_gravar.Text = "ToolStripButton1"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(194, 22)
        Me.ToolStripLabel1.Text = "Digite um parâmetro de pesquisa:"
        '
        'txt_buscar
        '
        Me.txt_buscar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_buscar.Name = "txt_buscar"
        Me.txt_buscar.Size = New System.Drawing.Size(100, 25)
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(111, 22)
        Me.ToolStripLabel2.Text = "Selecione o campo"
        '
        'cmb_campo
        '
        Me.cmb_campo.Name = "cmb_campo"
        Me.cmb_campo.Size = New System.Drawing.Size(121, 25)
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), System.Drawing.Image)
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "ToolStripButton1"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(970, 450)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.dgv_dados)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.dgv_dados, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents LivrosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents dgv_dados As DataGridView
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents btn_gravar As ToolStripButton
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents txt_buscar As ToolStripTextBox
    Friend WithEvents ToolStripLabel2 As ToolStripLabel
    Friend WithEvents cmb_campo As ToolStripComboBox
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents id_produto As DataGridViewTextBoxColumn
    Friend WithEvents txt_descricao As DataGridViewTextBoxColumn
    Friend WithEvents txt_categoria As DataGridViewTextBoxColumn
    Friend WithEvents txt_quantidade As DataGridViewTextBoxColumn
    Friend WithEvents txt_marca As DataGridViewTextBoxColumn
    Friend WithEvents txt_precoVenda As DataGridViewTextBoxColumn
    Friend WithEvents txt_dataLote As DataGridViewTextBoxColumn
    Friend WithEvents Coluna5 As DataGridViewImageColumn
    Friend WithEvents Coluna6 As DataGridViewImageColumn

    Private Sub VendasToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Friend WithEvents CadastroDeLivroToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConsultaDeLivroToolStripMenuItem As ToolStripMenuItem



End Class