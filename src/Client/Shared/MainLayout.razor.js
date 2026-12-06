// Updates the app when a new version is released.
let reloading = false;

// Reloads the page when a new version of the app takes over from the one that controlled it. The first install also
// takes control of the page, possibly after this is called, and needs no reload.
export function reloadOnNewVersion() {
    if (!('serviceWorker' in navigator)) return;
    let controller = navigator.serviceWorker.controller;
    navigator.serviceWorker.addEventListener('controllerchange', () => {
        const replaced = controller !== null;
        controller = navigator.serviceWorker.controller;
        if (!replaced || reloading) return;
        reloading = true;
        window.location.reload();
    });
}

// Asks the browser to look for a new version of the app now, instead of at the next visit.
export async function lookForNewVersion() {
    if (!('serviceWorker' in navigator)) return false;
    const registration = await navigator.serviceWorker.getRegistration();
    if (!registration) return false;
    await registration.update();
    return true;
}
