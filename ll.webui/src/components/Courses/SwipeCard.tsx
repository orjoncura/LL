import { motion, useMotionValue, useTransform, PanInfo } from "framer-motion";
import { useState, type MouseEvent as ReactMouseEvent } from "react";
import { useTranslations } from "next-intl";
import { RotateCw, Volume2 } from "lucide-react";
import "./SwipeCard.css";

interface SwipeCardProps {
  card: {
    id: number;
    title: string;
    description: string;
    backContent: string;
  };
  difficulty?: "easy" | "medium" | "hard";
  onSwipe: (direction: "left" | "right") => void;
  onFlip?: () => void;
  onPlayAudio?: () => void;
  direction: number;
}

export function SwipeCard({ card, difficulty, onSwipe, onFlip, onPlayAudio, direction }: SwipeCardProps) {
  const t = useTranslations();
  const [isFlipped, setIsFlipped] = useState(false);
  const x = useMotionValue(0);
  const rotate = useTransform(x, [-200, 0, 200], [-15, 0, 15]);

  const handleDragEnd = (_: MouseEvent | TouchEvent | PointerEvent, info: PanInfo) => {
    const threshold = 100;

    if (info.offset.x > threshold) {
      onSwipe("right");
    } else if (info.offset.x < -threshold) {
      onSwipe("left");
    }
  };

  const handleFlip = (flipped: boolean) => {
    setIsFlipped(flipped);
    onFlip?.();
  };

  const handlePlayAudio = (event: ReactMouseEvent) => {
    event.stopPropagation();
    onPlayAudio?.();
  };

  const difficultyLabels = {
    easy: t('courses.easy'),
    medium: t('courses.medium'),
    hard: t('courses.hard'),
  };

  return (
    <motion.div
      className="swipe-card-wrapper"
      style={{
        x,
        rotate,
      }}
      drag="x"
      dragConstraints={{ left: 0, right: 0 }}
      onDragEnd={handleDragEnd}
      initial={{ x: direction > 0 ? 400 : -400, opacity: 0 }}
      animate={{ x: 0, opacity: 1 }}
      exit={{ x: direction > 0 ? 400 : -400, opacity: 0 }}
      transition={{ type: "spring", stiffness: 300, damping: 30 }}
    >
      <motion.div
        className="swipe-card-inner"
        animate={{ rotateY: isFlipped ? 180 : 0 }}
        transition={{ duration: 0.6 }}
      >
        <div className="swipe-card-face swipe-card-front">
          <button
            onClick={() => handleFlip(true)}
            className="flip-button"
            title={t('courses.flip')}
          >
            <RotateCw className="icon-flip" />
          </button>
          {difficulty && (
            <div className={`difficulty-badge difficulty-${difficulty}`}>
              {difficultyLabels[difficulty]}
            </div>
          )}
          <div className="card-title-row">
            <h2 className="card-title">{card.title}</h2>
            <button
              type="button"
              onClick={handlePlayAudio}
              className="sound-button"
              title={t('courses.playAudio')}
              aria-label={t('courses.playAudio')}
            >
              <Volume2 className="icon-sound" />
            </button>
          </div>
          <p className="card-description">{card.description}</p>
        </div>

        <div className="swipe-card-face swipe-card-back">
          <button
            onClick={() => handleFlip(false)}
            className="flip-button"
            title={t('courses.flip')}
          >
            <RotateCw className="icon-flip" />
          </button>
          {difficulty && (
            <div className={`difficulty-badge difficulty-${difficulty}`}>
              {difficultyLabels[difficulty]}
            </div>
          )}
          <div>
            <h3 className="back-heading">{t('courses.answer')}</h3>
            <p className="back-content">{card.backContent}</p>
          </div>
        </div>
      </motion.div>
    </motion.div>
  );
}
