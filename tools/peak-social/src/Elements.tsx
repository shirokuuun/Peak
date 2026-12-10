import React from "react";
import {
  CanvasImage,
  Easing,
  Interactive,
  interpolate,
  staticFile,
  useCurrentFrame,
  useVideoConfig,
} from "remotion";
import { loadFont } from "@remotion/fonts";

void Promise.all([
  loadFont({
    family: "Inter",
    url: staticFile("fonts/Inter-Medium.ttf"),
    weight: "500",
  }),
  loadFont({
    family: "Inter",
    url: staticFile("fonts/Inter-SemiBold.ttf"),
    weight: "600",
  }),
  loadFont({
    family: "Inter",
    url: staticFile("fonts/Inter-Bold.ttf"),
    weight: "700",
  }),
]);

export const Mark = ({
  size = 52,
  light = false,
}: {
  size?: number;
  light?: boolean;
}) => (
  <div
    style={{
      display: "flex",
      alignItems: "center",
      gap: size * 0.25,
      color: light ? "#f7f7f2" : "#10120f",
    }}
  >
    <CanvasImage
      src={staticFile("peak.png")}
      style={{ width: size, height: size, borderRadius: size * 0.23 }}
    />
    <span
      style={{
        fontSize: size * 0.72,
        fontWeight: 600,
        letterSpacing: -size * 0.045,
      }}
    >
      Peak
    </span>
  </div>
);

export const Chrome = ({ dark = false }: { dark?: boolean }) => {
  const { width, height } = useVideoConfig();
  const portrait = height > width;
  return (
    <>
      <div style={{ position: "absolute", top: portrait ? 130 : 58, left: 80 }}>
        <Mark size={portrait ? 56 : 48} light={dark} />
      </div>
      <div
        style={{
          position: "absolute",
          top: portrait ? 145 : 68,
          right: 80,
          fontSize: portrait ? 26 : 22,
          letterSpacing: 3,
          fontWeight: 600,
          color: dark ? "#a3a69e" : "#6a6c65",
        }}
      >
        FOR WINDOWS
      </div>
    </>
  );
};

const TitleInner = ({
  children,
  style,
}: {
  children: React.ReactNode;
  style: React.CSSProperties;
}) => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  return (
    <div style={style}>
      <Interactive.Div
        name="Headline entrance"
        style={{
          whiteSpace: "pre-line",
          fontWeight: 600,
          lineHeight: 1.02,
          letterSpacing: "-0.065em",
          opacity: interpolate(frame, [0, 0.3 * fps], [0, 1], {
            extrapolateRight: "clamp",
          }),
          translate: interpolate(
            frame,
            [0, 0.7 * fps],
            ["0px 65px", "0px 0px"],
            {
              extrapolateRight: "clamp",
              easing: Easing.bezier(0.16, 1, 0.3, 1),
            },
          ),
        }}
      >
        {children}
      </Interactive.Div>
    </div>
  );
};
export const Title = Interactive.create({
  Component: TitleInner,
  layout: "none",
  schema: { ...Interactive.textSchema, ...Interactive.childrenSchema },
});

const CaptureInner = ({
  asset,
  style,
}: {
  asset: string;
  style: React.CSSProperties;
}) => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  return (
    <div style={style}>
      <Interactive.Div
        name="Native interface motion"
        style={{
          opacity: interpolate(frame, [0, 0.25 * fps], [0, 1], {
            extrapolateRight: "clamp",
          }),
          translate: interpolate(
            frame,
            [0, 0.85 * fps],
            ["0px 90px", "0px 0px"],
            {
              extrapolateRight: "clamp",
              easing: Easing.bezier(0.16, 1, 0.3, 1),
            },
          ),
          scale: interpolate(
            frame,
            [0, 0.9 * fps, 3.5 * fps],
            [0.91, 1, 1.025],
            {
              extrapolateRight: "clamp",
              easing: Easing.bezier(0.16, 1, 0.3, 1),
            },
          ),
        }}
      >
        <CanvasImage
          src={staticFile(asset)}
          style={{ width: "100%", display: "block" }}
        />
      </Interactive.Div>
    </div>
  );
};
export const Capture = Interactive.create({
  Component: CaptureInner,
  layout: "none",
  schema: {
    asset: {
      type: "string",
      default: "native/01-music.png",
      description: "Native Peak capture",
    },
  },
});

// Decorative equalizer: one generated animation, intentionally edited as a group.
export const Equalizer = () => {
  const frame = useCurrentFrame();
  return (
    <div
      style={{
        display: "flex",
        gap: 10,
        alignItems: "center",
        height: 70,
        justifyContent: "center",
      }}
    >
      {Array.from({ length: 25 }, (_, i) => (
        <div
          key={i}
          style={{
            width: 6,
            height:
              10 +
              46 *
                Math.abs(Math.sin(frame * 0.13 + i * 0.63)) *
                Math.sin(((i + 1) / 26) * Math.PI),
            borderRadius: 5,
            background: "#657653",
          }}
        />
      ))}
    </div>
  );
};

export const Icon = ({
  kind,
}: {
  kind: "music" | "timer" | "notes" | "work";
}) => (
  <svg
    width="64"
    height="64"
    viewBox="0 0 64 64"
    fill="none"
    stroke="currentColor"
    strokeWidth="3.5"
    strokeLinecap="round"
    strokeLinejoin="round"
    aria-hidden="true"
  >
    {kind === "music" ? (
      <>
        <path d="M25 44V17l26-5v27M25 22l26-5" />
        <ellipse cx="17" cy="46" rx="8" ry="6" />
        <ellipse cx="43" cy="41" rx="8" ry="6" />
      </>
    ) : null}
    {kind === "timer" ? (
      <>
        <circle cx="32" cy="36" r="20" />
        <path d="M26 6h12M32 6v10M32 36l9-10M48 17l5-5" />
      </>
    ) : null}
    {kind === "notes" ? (
      <>
        <rect x="13" y="9" width="38" height="47" rx="7" />
        <path d="M22 23h20M22 32h20M22 41h12" />
      </>
    ) : null}
    {kind === "work" ? (
      <>
        <rect x="11" y="19" width="42" height="35" rx="7" />
        <path d="M23 19v-7h18v7M22 36l7 7 14-15" />
      </>
    ) : null}
  </svg>
);
