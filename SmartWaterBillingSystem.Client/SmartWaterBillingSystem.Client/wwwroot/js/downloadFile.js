const invoicePdfTabs = new Map();

window.downloadFileFromStream = async (fileName, contentStreamReference) => {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer], { type: "application/pdf" });
    const url = URL.createObjectURL(blob);

    const anchor = document.createElement("a");
    anchor.href = url;
    anchor.download = fileName ?? "";
    anchor.click();
    anchor.remove();

    URL.revokeObjectURL(url);
};

window.openInvoicePdfTab = (tabId) => {
    const tab = window.open("about:blank", "_blank");

    if (!tab)
        return false;

    invoicePdfTabs.set(tabId, tab);
    return true;
};

window.showInvoicePdfInTab = async (tabId, contentStreamReference) => {
    const tab = invoicePdfTabs.get(tabId);

    if (!tab || tab.closed) {
        invoicePdfTabs.delete(tabId);
        return false;
    }

    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer], { type: "application/pdf" });
    const url = URL.createObjectURL(blob);

    tab.location.replace(url);
    invoicePdfTabs.delete(tabId);

    setTimeout(() => URL.revokeObjectURL(url), 60000);

    return true;
};

window.closeInvoicePdfTab = (tabId) => {
    const tab = invoicePdfTabs.get(tabId);
    invoicePdfTabs.delete(tabId);

    if (tab && !tab.closed)
        tab.close();
};