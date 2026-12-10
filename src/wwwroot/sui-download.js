// Saves a .NET stream as a file: object URL + a temporary anchor with "download".
export async function download(fileName, contentType, streamReference) {
    const buffer = await streamReference.arrayBuffer();
    const url = URL.createObjectURL(new Blob([buffer], { type: contentType || 'application/octet-stream' }));
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = fileName;
    anchor.hidden = true;
    document.body.appendChild(anchor);
    try {
        anchor.click();
    } finally {
        anchor.remove();
        // Some browsers start the download asynchronously; keep the URL alive briefly.
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }
}
