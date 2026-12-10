import { Composition, Folder } from "remotion";
import { PeakSocial } from "./Composition";
import { Feature } from "./Scenes";

export const RemotionRoot = () => (
  <>
    <Composition
      id="Peak-Social-Wide"
      component={PeakSocial}
      width={1920}
      height={1080}
      fps={30}
      durationInFrames={720}
    />
    <Composition
      id="Peak-Social-Vertical"
      component={PeakSocial}
      width={1080}
      height={1920}
      fps={30}
      durationInFrames={720}
    />
    <Folder name="Editable-scenes">
      <Composition
        id="Feature-detail"
        component={Feature}
        width={1920}
        height={1080}
        fps={30}
        durationInFrames={105}
        defaultProps={{
          title: "Your AI limits.\nOne glance.",
          detail: "Codex + Claude.\nRemaining usage and reset times.",
          asset: "native/05-usage.png",
          dark: true,
          tall: true,
          music: false,
          style: {
            backgroundColor: "#141810",
            fontFamily: "Inter",
            fontWeight: 500,
          },
        }}
      />
    </Folder>
  </>
);
