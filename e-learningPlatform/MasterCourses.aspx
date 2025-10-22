<%@ Page Title="Master Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MasterCourses.aspx.cs" Inherits="e_learningPlatform.MasterCourse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        /* ======== Modern Dashboard Theme ======== */
        :root {
            --bg: hsl(220, 25%, 97%);
            --card: #fff;
            --border: hsl(220, 15%, 90%);
            --text: hsl(220, 20%, 20%);
            --muted-text: hsl(220, 10%, 45%);
            --primary: hsl(230, 70%, 55%);
            --primary-hover: hsl(230, 70%, 50%);
            --danger: hsl(0, 70%, 55%);
            --radius: 0.75rem;
        }

        body {
            background-color: var(--bg);
            font-family: 'Inter', system-ui, sans-serif;
        }

        /* ======== Layout ======== */
        .page-container {
            padding: 2.5rem;
            max-width: 1000px;
            margin: 0 auto;
            color: var(--text);
        }

        .page-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 1.5rem;
            border-bottom: 1px solid var(--border);
            padding-bottom: 1rem;
        }

        .page-header h1 {
            font-size: 1.875rem;
            font-weight: 700;
            color: var(--text);
        }

        .subtitle {
            color: var(--muted-text);
            font-size: 0.9rem;
        }

        /* ======== Form ======== */
        .form-card {
            background-color: var(--card);
            border: 1px solid var(--border);
            border-radius: var(--radius);
            padding: 1.5rem;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
            margin-bottom: 2rem;
            transition: box-shadow 0.2s ease;
        }

        .form-card:hover {
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.06);
        }

        .form-row {
            display: flex;
            flex-wrap: wrap;
            gap: 1rem;
            align-items: center;
        }

        .form-input,
        .form-select {
            flex: 1;
            min-width: 200px;
            padding: 0.6rem 0.75rem;
            border: 1px solid var(--border);
            border-radius: 0.5rem;
            font-size: 0.95rem;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }

        .form-input:focus,
        .form-select:focus {
            outline: none;
            border-color: var(--primary);
            box-shadow: 0 0 0 2px hsl(230, 70%, 55%, 0.25);
        }

        .btn-primary {
            background-color: var(--primary);
            color: white;
            padding: 0.6rem 1.25rem;
            border: none;
            border-radius: 0.5rem;
            font-weight: 500;
            cursor: pointer;
            transition: all 0.25s ease;
            box-shadow: 0 2px 5px hsl(230, 70%, 55%, 0.3);
        }

        .btn-primary:hover {
            background-color: var(--primary-hover);
            transform: translateY(-1px);
            box-shadow: 0 4px 10px hsl(230, 70%, 55%, 0.3);
        }

        /* ======== GridView ======== */
        .grid-card {
            background-color: var(--card);
            border: 1px solid var(--border);
            border-radius: var(--radius);
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.04);
            overflow: hidden;
        }

        .gridview {
            width: 100%;
            border-collapse: collapse;
            font-size: 0.95rem;
        }

        .gridview th {
            background-color: hsl(230, 70%, 96%);
            color: hsl(230, 50%, 30%);
            text-align: left;
            font-weight: 600;
            padding: 0.75rem 1rem;
            border-bottom: 1px solid var(--border);
            text-transform: uppercase;
            letter-spacing: 0.03em;
            font-size: 0.8rem;
        }

        .gridview td {
            padding: 0.8rem 1rem;
            border-bottom: 1px solid var(--border);
            color: var(--text);
        }

        .gridview tr:hover {
            background-color: hsl(230, 70%, 98%);
            transition: background-color 0.2s ease;
        }

        /* ======== Status Badges ======== */
        .badge {
            display: inline-block;
            padding: 0.3rem 0.75rem;
            border-radius: 9999px;
            font-size: 0.75rem;
            font-weight: 600;
            text-transform: capitalize;
        }

        .badge-active {
            background-color: var(--primary);
            color: white;
        }

        .badge-inactive {
            background-color: hsl(220, 15%, 90%);
            color: var(--text);
        }

        /* ======== Actions ======== */
        .action-btn {
            background: none;
            border: none;
            color: var(--danger);
            font-weight: 500;
            cursor: pointer;
            transition: color 0.2s ease;
        }

        .action-btn:hover {
            color: hsl(0, 70%, 45%);
            text-decoration: underline;
        }

        @media (max-width: 640px) {
            .form-row {
                flex-direction: column;
                align-items: stretch;
            }

            .btn-primary {
                width: 100%;
            }
        }
    </style>

    <div class="page-container">
        <!-- Header -->
        <div class="page-header">
            <div>
                <h1>Master Courses</h1>
                <p class="subtitle">Manage your master course categories and their statuses</p>
            </div>
        </div>

        <!-- Add Course Card -->
        <div class="form-card">
            <div class="form-row">
                <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-input" placeholder="Enter course name" />
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                </asp:DropDownList>
                <asp:Button ID="btnAdd" runat="server" Text="Add Course" CssClass="btn-primary" OnClick="btnAdd_Click" />
            </div>
        </div>

        <!-- Table Card -->
        <div class="grid-card">
            <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="False" CssClass="gridview" OnRowCommand="gvCourses_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Course Name" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <%# Eval("Status").ToString().ToLower() == "active"
                                ? "<span class='badge badge-active'>Active</span>"
                                : "<span class='badge badge-inactive'>Inactive</span>" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteCourse"
                                CommandArgument='<%# Eval("Id") %>' CssClass="action-btn">
                                Delete
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
