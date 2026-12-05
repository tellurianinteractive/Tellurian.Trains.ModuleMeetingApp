// Calls back when the page becomes visible again, for example when a phone app returns from the background,
// where the browser may have closed the clock's event stream.
export function listenForPageVisible(dotNetReference) {
    const handler = () => {
        if (document.visibilityState === 'visible') dotNetReference.invokeMethodAsync('OnPageVisibleAsync');
    };
    document.addEventListener('visibilitychange', handler);
    return { stop: () => document.removeEventListener('visibilitychange', handler) };
}
