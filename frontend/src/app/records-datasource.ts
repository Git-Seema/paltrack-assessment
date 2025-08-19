import AspNetData from 'devextreme-aspnet-data-nojquery';

export function createRecordsStore() {
  return AspNetData.createStore({
    key: 'Id',
    loadUrl: '/api/records/load',
    loadMethod: 'POST',
    onBeforeSend: (method, ajaxOptions) => {
      if (method === 'load') {
        ajaxOptions.contentType = 'application/json';
        if (ajaxOptions.data && typeof ajaxOptions.data !== 'string') {
          ajaxOptions.data = JSON.stringify(ajaxOptions.data);
        }
      }

      const token = localStorage.getItem('paltrack.jwt');
      if (token) {
        ajaxOptions.headers = {
          ...(ajaxOptions.headers || {}),
          Authorization: `Bearer ${token}`,
        };
      }
    },
  });
}
