// Starts .NET the first time a demo needs it, because it is by far the largest part of the page.
let running;

/** Resolves to the C# demo classes by name. `onProgress` gets how much has arrived, from 0 to 1. */
export function startDotnet(onProgress) {
  running ??= (async () => {
    const { dotnet } = await import('./_framework/dotnet.js');
    const { getAssemblyExports, getConfig } = await dotnet
      .withModuleConfig({ onDownloadResourceProgress: (loaded, total) => listeners.forEach(tell => tell(total ? loaded / total : 0)) })
      .create();
    const classes = await getAssemblyExports(getConfig().mainAssemblyName);
    return classes.Groundwork.Site;
  })().catch(error => { running = undefined; throw error; });
  if (onProgress) {
    listeners.add(onProgress);
    running.finally(() => listeners.delete(onProgress)).catch(() => {});
  }
  return running;
}

const listeners = new Set();
