import {
  CanvasImage,
  Easing,
  Interactive,
  interpolate,
  Sequence,
  staticFile,
  useCurrentFrame,
  useVideoConfig,
} from "remotion";
import { Capture, Chrome, Equalizer, Icon, Mark, Title } from "./Elements";

const IntroInner = () => {
  const frame = useCurrentFrame();
  const { fps, width, height } = useVideoConfig();
  const portrait = height > width;
  return (
    <>
      <Chrome />
      <div
        style={{
          position: "absolute",
          top: portrait ? 450 : 285,
          left: 80,
          right: 80,
          textAlign: "center",
        }}
      >
        <Title name="Opening hook" style={{ fontSize: portrait ? 132 : 160 }}>
          Your day.
        </Title>
        <Sequence from={0.65 * fps} layout="none">
          <Title
            name="Opening promise"
            style={{
              fontSize: portrait ? 112 : 160,
              marginTop: 14,
              color: "#777b70",
            }}
          >
            One small notch.
          </Title>
        </Sequence>
      </div>
      <div
        style={{
          position: "absolute",
          top: portrait ? 1080 : 720,
          left: 0,
          width: "100%",
          display: "flex",
          justifyContent: "center",
        }}
      >
        <Interactive.Div
          name="Notch reveal"
          style={{
            width: 560,
            height: 100,
            borderRadius: 36,
            backgroundColor: "#090a09",
            scale: interpolate(frame, [1.4 * fps, 2.3 * fps], [0.01, 1], {
              extrapolateLeft: "clamp",
              extrapolateRight: "clamp",
              easing: Easing.bezier(0.16, 1, 0.3, 1),
            }),
            boxShadow: "0 24px 50px #13150c20",
          }}
        >
          <CanvasImage
            src={staticFile("native/08-desktop.png")}
            style={{ width: "100%", height: "100%", objectFit: "contain" }}
          />
        </Interactive.Div>
        <div
          style={{
            position: "absolute",
            width: 560,
            height: 100,
            display: "flex",
            justifyContent: "space-around",
            alignItems: "center",
            color: "#141711",
            opacity: interpolate(frame, [1.3 * fps, 1.8 * fps], [1, 0], {
              extrapolateLeft: "clamp",
              extrapolateRight: "clamp",
            }),
            scale: interpolate(frame, [0, 1.3 * fps, 1.8 * fps], [1, 1, 0.2], {
              extrapolateRight: "clamp",
            }),
          }}
        >
          <Icon kind="music" />
          <Icon kind="timer" />
          <Icon kind="notes" />
          <Icon kind="work" />
        </div>
      </div>
    </>
  );
};
export const Intro = Interactive.create({
  Component: IntroInner,
  layout: "absolute-fill",
  schema: { ...Interactive.backgroundSchema },
});

const RevealInner = () => {
  const frame = useCurrentFrame();
  const { fps, width, height } = useVideoConfig();
  const portrait = height > width;
  return (
    <>
      <Chrome />
      <div
        style={{
          position: "absolute",
          left: 80,
          right: 80,
          top: portrait ? 345 : 190,
          textAlign: "center",
        }}
      >
        <Title
          name="Product introduction"
          style={{ fontSize: portrait ? 136 : 148 }}
        >
          Meet Peak.
        </Title>
        <Interactive.Div
          name="Product definition"
          style={{
            marginTop: 26,
            fontSize: 44,
            color: "#676b62",
            opacity: interpolate(frame, [0.3 * fps, 0.7 * fps], [0, 1], {
              extrapolateLeft: "clamp",
              extrapolateRight: "clamp",
            }),
          }}
        >
          Your Windows day, within reach.
        </Interactive.Div>
      </div>
      <Interactive.Div
        name="Desktop silhouette"
        style={{
          position: "absolute",
          top: portrait ? 800 : 510,
          left: portrait ? 95 : 295,
          width: portrait ? 890 : 1330,
          height: portrait ? 660 : 760,
          border: "3px solid #d3d6cd",
          borderRadius: 30,
          backgroundColor: "#e9ece3",
          boxShadow: "0 40px 90px #232b1510",
          translate: interpolate(frame, [0, fps], ["0px 150px", "0px 0px"], {
            extrapolateRight: "clamp",
            easing: Easing.bezier(0.16, 1, 0.3, 1),
          }),
        }}
      >
        <div
          style={{
            height: "100%",
            borderRadius: 28,
            overflow: "hidden",
            background:
              "radial-gradient(ellipse at 40% 100%, #ccd7bb, transparent 65%)",
          }}
        >
          <div
            style={{
              width: "60%",
              height: 2,
              background: "#d4dbca",
              position: "absolute",
              top: 300,
              left: "20%",
            }}
          />
          <div
            style={{
              width: "45%",
              height: 2,
              background: "#d4dbca",
              position: "absolute",
              top: 340,
              left: "20%",
            }}
          />
          <CanvasImage
            src={staticFile("native/08-desktop.png")}
            style={{
              position: "absolute",
              top: 0,
              width: portrait ? 560 : 620,
              left: "50%",
              translate: "-50% 0",
            }}
          />
        </div>
      </Interactive.Div>
      <Interactive.Div
        name="Desktop callout"
        style={{
          position: "absolute",
          top: portrait ? 1060 : 740,
          left: 0,
          width: "100%",
          textAlign: "center",
          fontSize: 38,
          color: "#6d7663",
          opacity: interpolate(frame, [0.8 * fps, 1.3 * fps], [0, 1], {
            extrapolateLeft: "clamp",
            extrapolateRight: "clamp",
          }),
        }}
      >
        Right at the top of your screen.
      </Interactive.Div>
    </>
  );
};
export const Reveal = Interactive.create({
  Component: RevealInner,
  layout: "absolute-fill",
  schema: { ...Interactive.backgroundSchema },
});

type FeatureProps = {
  title: string;
  detail: string;
  asset: string;
  dark: boolean;
  tall: boolean;
  music: boolean;
};
const FeatureInner = ({
  title,
  detail,
  asset,
  dark,
  tall,
  music,
}: FeatureProps) => {
  const { width, height } = useVideoConfig();
  const portrait = height > width;
  return (
    <>
      <Chrome dark={dark} />
      <div
        style={{
          position: "absolute",
          top: portrait ? 340 : tall ? 300 : 205,
          left: portrait ? 90 : 115,
          width: portrait ? 900 : tall ? 770 : 1690,
          textAlign: tall && !portrait ? "left" : "center",
        }}
      >
        <Title
          name="Feature headline"
          style={{
            fontSize: portrait ? 110 : tall ? 111 : 124,
            color: dark ? "#f7f7f2" : "#11140e",
          }}
        >
          {title}
        </Title>
        <Interactive.Div
          name="Feature explanation"
          style={{
            marginTop: 32,
            fontSize: portrait ? 40 : 36,
            lineHeight: 1.35,
            color: dark ? "#b2b6a9" : "#6a7060",
            whiteSpace: "pre-line",
          }}
        >
          {detail}
        </Interactive.Div>
      </div>
      <Capture
        name="Actual Peak UI"
        asset={asset}
        style={{
          position: "absolute",
          width: portrait ? 900 : tall ? 800 : 1100,
          left: portrait ? 90 : tall ? 990 : 410,
          top: portrait ? (tall ? 755 : 920) : tall ? 160 : 450,
          filter: dark
            ? "drop-shadow(0 0 1px #7a8073)"
            : "drop-shadow(0 25px 35px #17220d25)",
        }}
      />
      {music ? (
        <div
          style={{
            position: "absolute",
            top: portrait ? 1440 : 985,
            width: "100%",
          }}
        >
          <Equalizer />
        </div>
      ) : null}
    </>
  );
};
export const Feature = Interactive.create({
  Component: FeatureInner,
  layout: "absolute-fill",
  schema: {
    ...Interactive.backgroundSchema,
    title: { type: "string", default: "", description: "Headline" },
    detail: { type: "string", default: "", description: "Supporting copy" },
    asset: { type: "string", default: "", description: "Peak capture" },
    dark: { type: "boolean", default: false, description: "Dark background" },
    tall: {
      type: "boolean",
      default: false,
      description: "Tall interface layout",
    },
    music: {
      type: "boolean",
      default: false,
      description: "Animated equalizer",
    },
  },
});

const SmallInner = () => {
  const { width, height } = useVideoConfig();
  const portrait = height > width;
  return (
    <>
      <Chrome />
      <div
        style={{
          position: "absolute",
          left: 80,
          right: 80,
          top: portrait ? 520 : 310,
          textAlign: "center",
        }}
      >
        <Title
          name="Quiet product statement"
          style={{ fontSize: portrait ? 122 : 158 }}
        >
          Small by design.
        </Title>
        <Title
          name="Emotional benefit"
          from={12}
          style={{
            fontSize: portrait ? 104 : 138,
            color: "#737b67",
            marginTop: 20,
          }}
        >
          Space for your day.
        </Title>
      </div>
      <Capture
        name="Compact native notch"
        asset="native/08-desktop.png"
        style={{
          position: "absolute",
          top: portrait ? 1100 : 735,
          left: "50%",
          translate: "-50% 0",
          width: portrait ? 640 : 720,
          filter: "drop-shadow(0 20px 25px #1c251f20)",
        }}
      />
    </>
  );
};
export const Small = Interactive.create({
  Component: SmallInner,
  layout: "absolute-fill",
  schema: { ...Interactive.backgroundSchema },
});

const EndInner = () => {
  const frame = useCurrentFrame();
  const { width, height, fps } = useVideoConfig();
  const portrait = height > width;
  return (
    <>
      <div
        style={{
          position: "absolute",
          width: "100%",
          top: portrait ? 390 : 215,
          display: "flex",
          justifyContent: "center",
        }}
      >
        <Mark size={portrait ? 160 : 130} />
      </div>
      <div
        style={{
          position: "absolute",
          top: portrait ? 680 : 415,
          left: 80,
          right: 80,
          textAlign: "center",
        }}
      >
        <Title name="Closing promise" style={{ fontSize: portrait ? 98 : 126 }}>
          {"A little space.\nFor your whole day."}
        </Title>
      </div>
      <Interactive.Div
        name="Closing invitation"
        style={{
          position: "absolute",
          top: portrait ? 1120 : 760,
          left: "50%",
          translate: "-50% 0",
          borderRadius: 60,
          padding: "25px 48px",
          backgroundColor: "#c6ed8b",
          color: "#233014",
          fontSize: 36,
          fontWeight: 600,
          whiteSpace: "nowrap",
          opacity: interpolate(frame, [0.4 * fps, 0.8 * fps], [0, 1], {
            extrapolateLeft: "clamp",
            extrapolateRight: "clamp",
          }),
        }}
      >
        Discover Peak ↗
      </Interactive.Div>
      <Interactive.Div
        name="Supported platform"
        style={{
          position: "absolute",
          top: portrait ? 1290 : 900,
          width: "100%",
          textAlign: "center",
          fontSize: 30,
          color: "#697060",
        }}
      >
        For Windows 10 & 11
      </Interactive.Div>
    </>
  );
};
export const End = Interactive.create({
  Component: EndInner,
  layout: "absolute-fill",
  schema: { ...Interactive.backgroundSchema },
});
