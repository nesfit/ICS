{
  pkgs,
  inputs',
  ...
}:
pkgs.mkShell {
  stdenv = pkgs.stdenvNoCc;
  nativeBuildInputs =
    with pkgs;
    [
      dotnetCorePackages.dotnet_10.sdk
      nodePackages.mermaid-cli
      nodejs_24
      http-server
      # Only for the lectures that have not been moved to Slidev yet.
      inputs'.nixpkgs-reveal-md.legacyPackages.reveal-md
    ]
    ++ pkgs.lib.optional stdenv.hostPlatform.isLinux chromium;

  # Browsers downloaded by Playwright do not run on NixOS. Libraries of the host would break this one.
  shellHook = pkgs.lib.optionalString pkgs.stdenv.hostPlatform.isLinux ''
    unset LD_LIBRARY_PATH
    export SLIDES_CHROMIUM=${pkgs.lib.getExe pkgs.chromium}
  '';
}
