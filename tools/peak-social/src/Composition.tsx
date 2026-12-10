import { AbsoluteFill, staticFile, Track, useVideoConfig } from "remotion";
import { Audio } from "@remotion/media";
import { End, Feature, Intro, Reveal, Small } from "./Scenes";

export const PeakSocial = () => {
  const { fps } = useVideoConfig();
  return (
    <AbsoluteFill
      style={{
        fontFamily: "Inter",
        fontWeight: 500,
        backgroundColor: "#f7f8f2",
        color: "#11140e",
      }}
    >
      <Track name="Story">
        <Intro
          name="Your day in one notch"
          durationInFrames={3 * fps}
          style={{ backgroundColor: "#f7f8f2" }}
        />
        <Reveal
          name="Meet Peak on Windows"
          from={3 * fps}
          durationInFrames={3 * fps}
          style={{ backgroundColor: "#f7f8f2" }}
        />
        <Feature
          name="Music within reach"
          from={6 * fps}
          durationInFrames={3 * fps}
          title="Keep your rhythm."
          detail="Music controls, a little closer."
          asset="native/01-music.png"
          dark={false}
          tall={false}
          music
          style={{ backgroundColor: "#edf1e5" }}
        />
        <Feature
          name="Make time to focus"
          from={9 * fps}
          durationInFrames={1.5 * fps}
          title="Make time."
          detail="A moment to focus."
          asset="native/02-timer.png"
          dark={false}
          tall={false}
          music={false}
          style={{ backgroundColor: "#f3eee6" }}
        />
        <Feature
          name="Catch a thought"
          from={10.5 * fps}
          durationInFrames={1.5 * fps}
          title="Catch a thought."
          detail="Ideas, kept close."
          asset="native/04-notes.png"
          dark={false}
          tall={false}
          music={false}
          style={{ backgroundColor: "#eeedf3" }}
        />
        <Feature
          name="AI usage at a glance"
          from={12 * fps}
          durationInFrames={3.5 * fps}
          title={"Your AI limits.\nOne glance."}
          detail={"Codex + Claude.\nRemaining usage and reset times."}
          asset="native/05-usage.png"
          dark
          tall
          music={false}
          style={{ backgroundColor: "#141810" }}
        />
        <Feature
          name="Codex attention"
          from={15.5 * fps}
          durationInFrames={3.5 * fps}
          title={"Know when\nyou’re needed."}
          detail={"See Codex activity.\nReview requests in Codex."}
          asset="native/06-codex.png"
          dark
          tall
          music={false}
          style={{ backgroundColor: "#141810" }}
        />
        <Small
          name="Small by design"
          from={19 * fps}
          durationInFrames={2 * fps}
          style={{ backgroundColor: "#f7f8f2" }}
        />
        <End
          name="Discover Peak"
          from={21 * fps}
          durationInFrames={3 * fps}
          style={{ backgroundColor: "#f7f8f2" }}
        />
      </Track>
      <Track name="Original sound">
        <Audio
          name="Peak original score and transition sounds"
          src={staticFile("peak-original.wav")}
          volume={0.8}
        />
      </Track>
    </AbsoluteFill>
  );
};
