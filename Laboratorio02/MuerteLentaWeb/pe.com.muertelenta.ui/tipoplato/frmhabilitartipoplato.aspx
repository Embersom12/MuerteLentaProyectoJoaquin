<%@ Page Title="" Language="C#" MasterPageFile="~/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitartipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmhabilitartipoplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
            <%--cuando trabajas con paginas maestras se diseña en esta etiqueta--%>
    <h1>Habilitacion de Tipo de Plato</h1>
    <form id="frmTipoPlato" runat="server">
        <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" CssClass="btn btn-warning" OnClick="btnHabilitar_Click" />
        <asp:Button ID="btnDeshabilitar" runat="server" Text="Deshabilitar" CssClass="btn btn-danger" OnClick="btnDeshabilitar_Click" />
        <asp:Button ID="btnRegresar" runat="server" Text="Regresar" CssClass="btn btn-dark" OnClick="btnRegresar_Click" />
        <asp:Label ID="lblCodTipp" runat="server" Text="Label" Visible="false"></asp:Label>
        <div class="mb-3"></div>
        <%--iniciando la tabla--%>
        <div class="table-responsive">
            <asp:GridView ID="gvTipoPlato" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-hover table-bordered" OnRowCommand="gvTipoPlato_RowCommand">
                <%--agregamos las columnas--%>
                <%--por cada columna de la tabla agregamos un Bounfield--%>
                <Columns>
                    <%--DataField: es el valor que va agregar y viene del BO--%>
                    <%--HeaderText: es el valor que va a mostrar en la cabecera de la tabla--%>
                    <asp:BoundField DataField="codigo" HeaderText="Codigo" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="nombre" HeaderText="Nombre" HeaderStyle-CssClass="table-dark" />
                    <%--estado trabaja con TemplateField por que viene true o false y lo convertimos a texto--%>
                    <asp:TemplateField HeaderText="Estado" HeaderStyle-CssClass="table-dark">
                        <ItemTemplate>
                            <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado":"Deshabilitado" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--agregamos un boton para la seleccion--%>
                    <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" HeaderStyle-CssClass="table-dark"/>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</asp:Content>
