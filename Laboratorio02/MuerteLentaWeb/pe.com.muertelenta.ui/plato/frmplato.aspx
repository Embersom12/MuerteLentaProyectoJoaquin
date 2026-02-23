<%@ Page Title="" Language="C#" MasterPageFile="~/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmplato" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--cuando trabajas con paginas maestras se diseña en esta etiqueta--%>
    <h1>Mantenimiento Plato</h1>
    <form id="Plato" runat="server">
        <div class="row">
            <div class="col-6">
                <asp:Label ID="Label1" runat="server" Text="Codigo:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtCod" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-6">
                <asp:Label ID="Label2" runat="server" Text="Nombre:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtNom" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <div class="row">
            <div class="col-6">
                <asp:Label ID="Label5" runat="server" Text="Descripcion:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtDes" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
            </div>
            <div class="col-6">
                <asp:Label ID="Label6" runat="server" Text="Precio:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtPre" runat="server" CssClass="form-control" TextMode="Number" step="0.01"></asp:TextBox>
            </div>
        </div>

        <div class="row">
            <div class="col-6">
                <asp:Label ID="Label9" runat="server" Text="Cantidad:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtCan" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
            </div>
            <div class="col-6">
                <asp:Label ID="Label7" runat="server" Text="Fecha de Preparacion:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtFecPre" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
        </div>

        <div class="row">
            <div class="col-6">
                <asp:Label ID="Label8" runat="server" Text="Fecha de Caducidad:" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtFecCad" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-6">
                <asp:Label ID="Label10" runat="server" Text="Tipo de Plato:" CssClass="form-label"></asp:Label>
                <asp:DropDownList ID="cboTipoPlato" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>
        </div>

        <div class="row">
            <div class="col-6">
                <asp:Label ID="Label11" runat="server" Text="Refrigerable:" CssClass="form-label"></asp:Label>
                <asp:DropDownList ID="cboRefrigerablePlato" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>
            <div class="col-6">
                <asp:Label ID="Label3" runat="server" Text="Estado:" CssClass="form-label"></asp:Label>
                <div class="mb-3 form-check">
                    <asp:CheckBox ID="chkEst" runat="server" CssClass="form-check-input" />
                    <asp:Label ID="Label4" runat="server" Text="Estado" CssClass="form-check-label"></asp:Label>
                </div>
            </div>
        </div>

        <div class="mb-3"></div>

        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-dark" OnClick="btnNuevo_Click" />
        <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-primary" OnClick="btnRegistrar_Click" />
        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-success" OnClick="btnActualizar_Click" />
        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
        <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" CssClass="btn btn-warning" OnClick="btnHabilitar_Click" />

        <div class="mb-3"></div>

        <%--iniciando la tabla--%>
        <div class="table-responsive">
            <asp:GridView ID="gvPlato" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-hover table-bordered" OnRowCommand="gvPlato_RowCommand">
                <Columns>
                    <asp:BoundField DataField="codigo" HeaderText="Codigo" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="nombre" HeaderText="Nombre" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="descripcion" HeaderText="Descripcion" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="precio" HeaderText="Precio" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="cantidad" HeaderText="Cantidad" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="fechaingreso" HeaderText="Fec. Ingreso" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="fechacaducidad" HeaderText="Fec. Caducidad" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="tipoplato.nombre" HeaderText="Tipo de Plato" HeaderStyle-CssClass="table-dark" />
                    <asp:BoundField DataField="refrigerableplato.nombre" HeaderText="Refrigerable Plato" HeaderStyle-CssClass="table-dark" />
                    <%--estado trabaja con TemplateField por que viene true o false y lo convertimos a texto--%>
                    <asp:TemplateField HeaderText="Estado" HeaderStyle-CssClass="table-dark">
                        <ItemTemplate>
                            <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado":"Deshabilitado" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--agregamos un boton para la seleccion--%>
                    <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" HeaderStyle-CssClass="table-dark" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</asp:Content>
