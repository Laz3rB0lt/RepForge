window.repForgeStorage = (() => {
    const databaseName = "RepForge";
    const storeName = "documents";
    const stateKey = "training-data";

    function openDatabase() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(databaseName, 1);
            request.onupgradeneeded = () => {
                if (!request.result.objectStoreNames.contains(storeName)) {
                    request.result.createObjectStore(storeName);
                }
            };
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error ?? new Error("Could not open RepForge storage."));
            request.onblocked = () => reject(new Error("RepForge storage is blocked by another open tab."));
        });
    }

    async function runTransaction(mode, action) {
        const database = await openDatabase();
        try {
            return await new Promise((resolve, reject) => {
                const transaction = database.transaction(storeName, mode);
                const request = action(transaction.objectStore(storeName));
                let result;
                request.onsuccess = () => { result = request.result; };
                request.onerror = () => reject(request.error ?? new Error("RepForge storage operation failed."));
                transaction.oncomplete = () => resolve(result);
                transaction.onerror = () => reject(transaction.error ?? new Error("RepForge storage transaction failed."));
                transaction.onabort = () => reject(transaction.error ?? new Error("RepForge storage transaction aborted."));
            });
        } finally {
            database.close();
        }
    }

    return {
        load: () => runTransaction("readonly", store => store.get(stateKey)),
        save: data => runTransaction("readwrite", store => store.put(data, stateKey)),
        download: (fileName, contents) => {
            const url = URL.createObjectURL(new Blob([contents], { type: "application/json" }));
            const link = document.createElement("a");
            link.href = url;
            link.download = fileName;
            link.click();
            URL.revokeObjectURL(url);
        }
    };
})();
