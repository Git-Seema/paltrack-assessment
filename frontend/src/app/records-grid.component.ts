// src/app/records-grid.component.ts
import { Component, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import CustomStore from 'devextreme/data/custom_store';
import { DxDataGridModule, DxButtonModule, DxDataGridComponent } from 'devextreme-angular';
import { RecordsService } from './records.service';
import { AuthService } from './auth.service';
import { exportDataGrid } from 'devextreme/excel_exporter';
import * as ExcelJS from 'exceljs';
import { saveAs } from 'file-saver';
import { firstValueFrom } from 'rxjs';
import { LoadRequest } from './shared/models';

// Optional: add typing for the native file picker (Chrome/Edge)
declare global {
  interface Window {
    showSaveFilePicker?: (options?: {
      suggestedName?: string;
      types?: Array<{
        description: string;
        accept: Record<string, string[]>;
      }>;
      excludeAcceptAllOption?: boolean;
    }) => Promise<any>;
  }
}

@Component({
  standalone: true,
  selector: 'app-records-grid',
  imports: [DxDataGridModule, DxButtonModule],
  styles: [],
  template: `
    <div class="page-wrap">
      <div class="card">
        <div class="card__header">
          <h2 class="card__title">Order Records</h2>
          <dx-button text="Logout" type="danger" stylingMode="outlined" (onClick)="logout()">
          </dx-button>
        </div>

        <div class="grid-host">
          <dx-data-grid
            [dataSource]="store"
            keyExpr="id"
            [showBorders]="true"
            [rowAlternationEnabled]="true"
            [columnAutoWidth]="true"
            [allowColumnResizing]="true"
            [remoteOperations]="{ paging: true, sorting: true }"
            (onToolbarPreparing)="onToolbarPreparing($event)"
            (onExporting)="exportToExcel($event)"
            #grid
          >
            <dxo-export [enabled]="true" [formats]="['xlsx']" [allowExportSelectedData]="false">
            </dxo-export>

            <dxo-search-panel
              [visible]="true"
              [width]="240"
              placeholder="Search..."
            ></dxo-search-panel>

            <dxo-paging [pageSize]="10"></dxo-paging>
            <dxo-pager
              [visible]="true"
              [displayMode]="'full'"
              [showNavigationButtons]="true"
              [showPageSizeSelector]="true"
              [allowedPageSizes]="[10, 20, 50]"
              [showInfo]="true"
            >
            </dxo-pager>

            <dxo-group-panel [visible]="true"></dxo-group-panel>
            <dxo-grouping [autoExpandAll]="true"></dxo-grouping>

            <dxi-column dataField="id" caption="ID" [width]="80"></dxi-column>
            <dxi-column dataField="company" caption="Company"></dxi-column>
            <dxi-column dataField="contactName" caption="Contact"></dxi-column>
            <dxi-column dataField="country" caption="Country"></dxi-column>
            <dxi-column
              dataField="orderTotal"
              caption="Total"
              dataType="number"
              format="#,##0.00"
            ></dxi-column>
            <dxi-column dataField="orderDate" caption="Order Date" dataType="date"></dxi-column>
          </dx-data-grid>
        </div>
      </div>
    </div>
  `,
})
export class RecordsGridComponent {
  store: CustomStore;
  @ViewChild('grid', { static: false }) grid!: DxDataGridComponent;

  constructor(private records: RecordsService, private auth: AuthService, private router: Router) {
    this.store = new CustomStore({
      key: 'id',
      load: (loadOptions: any) => {
        const s =
          Array.isArray(loadOptions.sort) && loadOptions.sort.length ? loadOptions.sort[0] : null;

        const toPascal = (name?: string | null) =>
          name ? name.charAt(0).toUpperCase() + name.slice(1) : null;

        const request: LoadRequest = {
          skip: loadOptions.skip ?? 0,
          take: loadOptions.take ?? 10,
          sortField: toPascal(typeof s?.selector === 'string' ? s.selector : null),
          descending: !!s?.desc,
        };

        return firstValueFrom(this.records.load(request));
      },
    });
  }
  onToolbarPreparing(e: any) {
    e.toolbarOptions.items.push({
      location: 'after',
      widget: 'dxButton',
      options: {
        icon: 'cleargroup', // DevExtreme icon (fallbacks to generic if not found)
        text: 'Clear Grouping',
        hint: 'Remove all grouping',
        stylingMode: 'outlined',
        onClick: () => this.clearGrouping(),
      },
    });
  }

  // Clears all grouping
  clearGrouping() {
    if (this.grid?.instance) {
      this.grid.instance.clearGrouping();
      // Optional: collapse all groups afterwards
      // this.grid.instance.collapseAll(-1);
    }
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

  exportToExcel = async (e: any) => {
    const workbook = new ExcelJS.Workbook();
    const worksheet = workbook.addWorksheet('Records');

    // Use DevExtreme's exportDataGrid to fill the worksheet
    // This will handle headers, data, and formatting
    await exportDataGrid({
      component: e.component,
      worksheet,
      autoFilterEnabled: true,
    });

    const buffer = await workbook.xlsx.writeBuffer();
    const blob = new Blob([buffer], {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    });

    const fileName = `Records_${new Date().toISOString().slice(0, 19).replace(/[:T]/g, '-')}.xlsx`;

    try {
      if (window.showSaveFilePicker) {
        const handle = await window.showSaveFilePicker({
          suggestedName: fileName,
          types: [
            {
              description: 'Excel Workbook',
              accept: {
                'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': ['.xlsx'],
              },
            },
          ],
          excludeAcceptAllOption: false,
        });
        const writable = await handle.createWritable();
        await writable.write(blob);
        await writable.close();
      } else {
        // Fallback for browsers without the File System Access API
        saveAs(blob, fileName);
      }
    } catch (err) {
      // User cancelled or other error — keep it quiet or replace with a toast
      console.warn('Export canceled or failed:', err);
    }

    // Prevent DevExtreme's built-in export behavior
    e.cancel = true;
  };
}
