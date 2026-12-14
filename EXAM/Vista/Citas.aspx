<%@ Page Title="Citas" Language="C#" MasterPageFile="~/Vista/Site1.Master" AutoEventWireup="true" CodeBehind="Citas.aspx.cs" Inherits="EXAM.Vista.Citas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Content/bootstrap.min.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container" style="margin-top:20px;">
        <h2>Citas</h2>

        <asp:Label ID="lblMensaje" runat="server" Visible="false"></asp:Label>

        <%-- Formulario (sirve para Agregar y Editar) --%>
        <div class="panel panel-default">
            <div class="panel-heading">
                <asp:Label ID="lblTituloForm" runat="server" Text="Nueva cita"></asp:Label>
            </div>
            <div class="panel-body">
                <asp:HiddenField ID="hfIdCita" runat="server" Value="0" />

                <div class="form-group">
                    <label>Paciente</label>
                    <asp:TextBox ID="txtPaciente" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPaciente" runat="server" ControlToValidate="txtPaciente"
                        ErrorMessage="Escribe el nombre del paciente" ForeColor="Red" Display="Dynamic" ValidationGroup="Cita" />
                </div>
                <div class="row">
                    <div class="col-sm-6 form-group">
                        <label>Fecha</label>
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txtFecha"
                            ErrorMessage="Selecciona la fecha" ForeColor="Red" Display="Dynamic" ValidationGroup="Cita" />
                    </div>
                    <div class="col-sm-6 form-group">
                        <label>Hora</label>
                        <asp:TextBox ID="txtHora" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvHora" runat="server" ControlToValidate="txtHora"
                            ErrorMessage="Selecciona la hora" ForeColor="Red" Display="Dynamic" ValidationGroup="Cita" />
                    </div>
                </div>
                <div class="form-group">
                    <label>Motivo</label>
                    <asp:TextBox ID="txtMotivo" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="200"></asp:TextBox>
                </div>

                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary"
                    OnClick="btnGuardar_Click" ValidationGroup="Cita" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-default"
                    OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>

        <%-- Lista de citas --%>
        <asp:GridView ID="gvCitas" runat="server" AutoGenerateColumns="false" DataKeyNames="IdCita"
            CssClass="table table-striped table-bordered" EmptyDataText="No hay citas registradas."
            OnRowCommand="gvCitas_RowCommand">
            <Columns>
                <asp:BoundField DataField="IdCita" HeaderText="#" />
                <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="Hora" HeaderText="Hora" DataFormatString="{0:hh\:mm}" />
                <asp:BoundField DataField="Motivo" HeaderText="Motivo" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEditar" runat="server" CommandName="Editar"
                            CommandArgument='<%# Eval("IdCita") %>' CssClass="btn btn-warning btn-xs"
                            CausesValidation="false">Editar</asp:LinkButton>
                        <asp:LinkButton ID="lnkEliminar" runat="server" CommandName="Eliminar"
                            CommandArgument='<%# Eval("IdCita") %>' CssClass="btn btn-danger btn-xs"
                            CausesValidation="false"
                            OnClientClick="return confirm('¿Seguro que quieres eliminar esta cita?');">Eliminar</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
