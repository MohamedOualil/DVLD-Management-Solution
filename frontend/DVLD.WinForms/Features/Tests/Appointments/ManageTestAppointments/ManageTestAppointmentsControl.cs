#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Features.Applications;
using DVLD.WinForms.Shared.Events;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Tests.Appointments.ManageTestAppointments
{
    public partial class ManageTestAppointmentsControl : UserControl, IManageTestAppointmentsView
    {
        private static readonly Image s_iconSearch = Properties.Resources.icons8_search_32;
        private static readonly Image s_iconServices = Properties.Resources.icons8_services_32;
        private static readonly Image s_iconVision = Properties.Resources.icons8_view_30;
        private static readonly Image s_iconWritten = Properties.Resources.icons8_note_48;
        private static readonly Image s_iconStreet = Properties.Resources.icons8_car_48;
        private static readonly Image s_iconTest = Properties.Resources.icons8_test_30;
        private static readonly Image s_iconHistory = Properties.Resources.icons8_history_48;

        private readonly SearchDebounceHelper _searchDebounce;
        private readonly ScreenStateComponent _screenState;
        private bool _suppressFilterEvents;

        public event EventHandler? LoadRequested;
        public event EventHandler<int>? PageRequested;
        public event EventHandler? SearchOrFilterChanged;
        public event EventHandler<ScheduleTestEventArgs>? ManageAppointmentsRequested;
        public event EventHandler<int>? ViewApplicationDetailsRequested;
        public event EventHandler<int>? ViewLicenseHistoryRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchTerm => txtSearch.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int StageFilterIndex => cbStageFilter.SelectedIndex;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int StatusFilterIndex => cbStatusFilter.SelectedIndex;

        public ManageTestAppointmentsControl()
        {
            InitializeComponent();
            DoubleBuffered = true;

            ApplicationsUIHelper.Configure(
                AppointmentsQueueGrid,
                paginationFooter,
                QueueActionMenu);

            ApplyVectorIcons();

            _searchDebounce = SearchDebounceHelper.Attach(
                txtSearch,
                RaiseFilterChanged,
                shouldSuppress: () => _suppressFilterEvents);

            Disposed += (_, _) =>
            {
                _searchDebounce.Dispose();
                QueueActionMenu.Dispose();
            };

            _suppressFilterEvents = true;
            cbStageFilter.SelectedIndex = 0;
            cbStatusFilter.SelectedIndex = 1; // Default to active 'New' exam queue
            _suppressFilterEvents = false;
            ApplyStagePillStyles(0);

            cbStageFilter.SelectedIndexChanged += (_, _) =>
            {
                _searchDebounce.CancelPending();
                ApplyStagePillStyles(cbStageFilter.SelectedIndex);
                RaiseFilterChanged();
            };
            cbStatusFilter.SelectedIndexChanged += (_, _) =>
            {
                _searchDebounce.CancelPending();
                RaiseFilterChanged();
            };

            btnStageAll.Click += (_, _) => SelectStageFromPill(0);
            btnStageVision.Click += (_, _) => SelectStageFromPill(1);
            btnStageWritten.Click += (_, _) => SelectStageFromPill(2);
            btnStageStreet.Click += (_, _) => SelectStageFromPill(3);

            btnManageSelected.Click += (_, _) => OpenCurrentStageForSelectedRow();
            AppointmentsQueueGrid.SelectionChanged += (_, _) => UpdateSelectionButtonState();
            AppointmentsQueueGrid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < AppointmentsQueueGrid.Rows.Count)
                    OpenCurrentStageForSelectedRow();
            };
            AppointmentsQueueGrid.CellMouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.RowIndex < AppointmentsQueueGrid.Rows.Count)
                {
                    AppointmentsQueueGrid.Rows[e.RowIndex].Selected = true;
                    AppointmentsQueueGrid.CurrentCell = AppointmentsQueueGrid.Rows[e.RowIndex].Cells["LocalID"];
                }
            };

            QueueActionMenu.Opening += (_, e) =>
            {
                if (AppointmentsQueueGrid.SelectedRows.Count == 0)
                {
                    e.Cancel = true;
                    return;
                }

                ConfigureActionMenuForSelectedRow();
            };
            menuOpenNextTest.Click += (_, _) => OpenCurrentStageForSelectedRow();
            menuVisionAppointments.Click += (_, _) => RaiseForSelectedRow(TestTypeEnum.VisionTest);
            menuWrittenAppointments.Click += (_, _) => RaiseForSelectedRow(TestTypeEnum.WrittenTest);
            menuStreetAppointments.Click += (_, _) => RaiseForSelectedRow(TestTypeEnum.StreetTest);
            menuShowApplication.Click += (_, _) => RaiseIdEvent(ViewApplicationDetailsRequested);
            menuLicenceHistory.Click += (_, _) => RaiseIdEvent(ViewLicenseHistoryRequested);

            paginationFooter.PageRequested += (_, page) => PageRequested?.Invoke(this, page);

            pnlToolbar.SizeChanged += (_, _) => ArrangeToolbarLayout();
            ArrangeToolbarLayout();

            _screenState = new ScreenStateComponent(this)
                .UsePagination(paginationFooter);
        }

        private void ArrangeToolbarLayout()
        {
            const int padding = 16;
            const int gap = 12;
            int totalWidth = pnlToolbar.ClientSize.Width;
            if (totalWidth < 400)
                return;

            int buttonWidth = Math.Clamp(btnManageSelected.Width, 190, 220);
            int buttonLeft = totalWidth - padding - buttonWidth;
            btnManageSelected.SetBounds(buttonLeft, 16, buttonWidth, 40);

            int statusWidth = Math.Clamp(cbStatusFilter.Width, 130, 160);
            int stageWidth = Math.Clamp(cbStageFilter.Width, 155, 190);
            int rightControlsWidth = statusWidth + gap + stageWidth + gap;
            int searchWidth = Math.Max(140, buttonLeft - padding - rightControlsWidth);

            txtSearch.SetBounds(padding, 16, searchWidth, 40);
            cbStageFilter.SetBounds(txtSearch.Right + gap, 16, stageWidth, 40);
            cbStatusFilter.SetBounds(cbStageFilter.Right + gap, 16, statusWidth, 40);
        }

        private void ManageTestAppointmentsControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayItems(IEnumerable<TestAppointmentQueueRowItem> items)
        {
            var list = items?.ToList() ?? [];
            AppointmentsQueueGrid.SuspendLayout();
            try
            {
                AppointmentsQueueGrid.Rows.Clear();

                foreach (var app in list)
                {
                    int rowIndex = AppointmentsQueueGrid.Rows.Add();
                    var row = AppointmentsQueueGrid.Rows[rowIndex];
                    row.Tag = app;
                    row.Cells["LocalID"].Value = app.LocalApplicationId;
                    row.Cells["FullName"].Value = app.FullName;
                    row.Cells["NationalNo"].Value = app.NationalNo;
                    row.Cells["DrivingClass"].Value = app.DrivingClass;
                    row.Cells["ApplicationDate"].Value = app.ApplicationDate;
                    row.Cells["ExamStage"].Value = app.StageLabel;
                    row.Cells["PassedTest"].Value = $"{app.PassedTests}/3";
                    row.Cells["PassedTestId"].Value = app.PassedTests;
                    row.Cells["StatusId"].Value = 0;
                }
            }
            finally
            {
                AppointmentsQueueGrid.ResumeLayout();
            }

            lblEmptyState.Visible = AppointmentsQueueGrid.Rows.Count == 0;
            UpdateSelectionButtonState();
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            paginationFooter.DisplayPagination(
                pageNumber,
                totalPages,
                totalCount,
                AppointmentsQueueGrid.Rows.Count,
                "exam applications");
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void SetKpiSummary(int totalActiveExams, int visionQueue, int writtenQueue, int streetQueue)
        {
            btnStageAll.Text = $"All Active Exams ({totalActiveExams})";
            btnStageVision.Text = $"Vision Test Queue ({visionQueue})";
            btnStageWritten.Text = $"Written Test Queue ({writtenQueue})";
            btnStageStreet.Text = $"Street Test Queue ({streetQueue})";
        }

        public void ShowError(string message)
        {
            if (AppointmentsQueueGrid.Rows.Count == 0)
            {
                lblEmptyState.Text = message;
                lblEmptyState.Visible = true;
            }

            if (FindForm() is { } form)
                Notifier.ShowError(form, message);
        }

        public void ShowWarning(string message)
        {
            if (AppointmentsQueueGrid.Rows.Count == 0)
            {
                lblEmptyState.Text = message;
                lblEmptyState.Visible = true;
            }

            if (FindForm() is { } form)
                Notifier.ShowWarning(form, message);
        }

        private void SelectStageFromPill(int index)
        {
            _suppressFilterEvents = true;
            try
            {
                cbStageFilter.SelectedIndex = index;
                if (cbStatusFilter.SelectedIndex != 1)
                    cbStatusFilter.SelectedIndex = 1;
            }
            finally
            {
                _suppressFilterEvents = false;
            }

            ApplyStagePillStyles(index);
            SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
        }

        private void RaiseFilterChanged()
        {
            if (!_suppressFilterEvents)
                SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ApplyStagePillStyles(int activeIndex)
        {
            StylePillButton(btnStageAll, activeIndex == 0);
            StylePillButton(btnStageVision, activeIndex == 1);
            StylePillButton(btnStageWritten, activeIndex == 2);
            StylePillButton(btnStageStreet, activeIndex == 3);
        }

        private void ApplyVectorIcons()
        {
            txtSearch.IconLeft = s_iconSearch;
            txtSearch.IconLeftSize = new Size(16, 16);
            txtSearch.TextOffset = new Point(0, 0);

            btnStageAll.Image = s_iconServices;
            btnStageVision.Image = s_iconVision;
            btnStageWritten.Image = s_iconWritten;
            btnStageStreet.Image = s_iconStreet;

            menuOpenNextTest.Image = s_iconTest;
            menuVisionAppointments.Image = s_iconVision;
            menuWrittenAppointments.Image = s_iconWritten;
            menuStreetAppointments.Image = s_iconStreet;
            menuShowApplication.Image = s_iconVision;
            menuLicenceHistory.Image = s_iconHistory;
        }

        private static void StylePillButton(Guna2Button button, bool active)
        {
            if (active)
            {
                button.FillColor = Color.FromArgb(13, 148, 136);
                button.BorderColor = Color.FromArgb(13, 148, 136);
                button.ForeColor = Color.White;
            }
            else
            {
                button.FillColor = Color.White;
                button.BorderColor = Color.FromArgb(226, 232, 240);
                button.ForeColor = Color.FromArgb(51, 65, 85);
            }

            button.ImageSize = new Size(15, 15);
            button.ImageOffset = new Point(-2, 0);
        }

        private void UpdateSelectionButtonState()
        {
            if (AppointmentsQueueGrid.SelectedRows.Count == 0 ||
                AppointmentsQueueGrid.SelectedRows[0].Tag is not TestAppointmentQueueRowItem app)
            {
                btnManageSelected.Enabled = false;
                btnManageSelected.Text = "Schedule / Manage Test ↗";
                return;
            }

            btnManageSelected.Enabled = app.CanManageTests;
            btnManageSelected.Text = app.PrimaryActionText;
        }

        private void ConfigureActionMenuForSelectedRow()
        {
            if (AppointmentsQueueGrid.SelectedRows.Count == 0 ||
                AppointmentsQueueGrid.SelectedRows[0].Tag is not TestAppointmentQueueRowItem app)
            {
                menuOpenNextTest.Enabled = false;
                menuVisionAppointments.Enabled = false;
                menuWrittenAppointments.Enabled = false;
                menuStreetAppointments.Enabled = false;
                return;
            }

            menuOpenNextTest.Enabled = app.CanManageTests;
            menuVisionAppointments.Enabled = app.CanOpenVision;
            menuWrittenAppointments.Enabled = app.CanOpenWritten;
            menuStreetAppointments.Enabled = app.CanOpenStreet;
        }

        private void OpenCurrentStageForSelectedRow()
        {
            if (AppointmentsQueueGrid.SelectedRows.Count == 0 ||
                AppointmentsQueueGrid.SelectedRows[0].Tag is not TestAppointmentQueueRowItem app ||
                !app.CanManageTests)
            {
                return;
            }

            ManageAppointmentsRequested?.Invoke(this, new ScheduleTestEventArgs(app.LocalApplicationId, app.NextTestType));
        }

        private void RaiseForSelectedRow(TestTypeEnum testType)
        {
            if (AppointmentsQueueGrid.SelectedRows.Count == 0 ||
                AppointmentsQueueGrid.SelectedRows[0].Tag is not TestAppointmentQueueRowItem app)
            {
                return;
            }

            ManageAppointmentsRequested?.Invoke(this, new ScheduleTestEventArgs(app.LocalApplicationId, testType));
        }

        private void RaiseIdEvent(EventHandler<int>? handler)
        {
            if (AppointmentsQueueGrid.SelectedRows.Count == 0 ||
                AppointmentsQueueGrid.SelectedRows[0].Tag is not TestAppointmentQueueRowItem app)
            {
                return;
            }

            handler?.Invoke(this, app.LocalApplicationId);
        }
    }
}
