<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Factur
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim ReportDataSource1 As Microsoft.Reporting.WinForms.ReportDataSource = New Microsoft.Reporting.WinForms.ReportDataSource()
        Me.FACTUREBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSet3 = New Projet_Final.DataSet3()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.FACTURETableAdapter = New Projet_Final.DataSet3TableAdapters.FACTURETableAdapter()
        CType(Me.FACTUREBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSet3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FACTUREBindingSource
        '
        Me.FACTUREBindingSource.DataMember = "FACTURE"
        Me.FACTUREBindingSource.DataSource = Me.DataSet3
        '
        'DataSet3
        '
        Me.DataSet3.DataSetName = "DataSet3"
        Me.DataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ReportViewer1
        '
        Me.ReportViewer1.AutoSize = True
        ReportDataSource1.Name = "DataSet1"
        ReportDataSource1.Value = Me.FACTUREBindingSource
        Me.ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1)
        Me.ReportViewer1.LocalReport.ReportEmbeddedResource = "Projet_Final.Fact.rdlc"
        Me.ReportViewer1.Location = New System.Drawing.Point(12, 22)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.Size = New System.Drawing.Size(570, 461)
        Me.ReportViewer1.TabIndex = 0
        '
        'FACTURETableAdapter
        '
        Me.FACTURETableAdapter.ClearBeforeFill = True
        '
        'Factur
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(606, 495)
        Me.Controls.Add(Me.ReportViewer1)
        Me.Name = "Factur"
        Me.Text = "Factur"
        CType(Me.FACTUREBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSet3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents FACTUREBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DataSet3 As Projet_Final.DataSet3
    Friend WithEvents FACTURETableAdapter As Projet_Final.DataSet3TableAdapters.FACTURETableAdapter
End Class
