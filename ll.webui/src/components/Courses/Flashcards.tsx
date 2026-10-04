"use client";

import { useEffect, useState } from "react";
import { useTranslations } from "next-intl";
import { SwipeCard } from "./SwipeCard";
import { ThumbsDown, Minus, ThumbsUp, ChevronLeft, ChevronRight } from "lucide-react";
import { AnimatePresence } from "framer-motion";
import { WordViewModel } from "@/utils/Models/models";
import { StreamAudio } from "@/utils/Controllers/CourseController";
import "./Flashcards.css";

const FLIP_HINT_STORAGE_KEY = "flashcards-flip-hint-seen";

interface FlashcardViewerProps {
  words: WordViewModel[];
}

export function FlashcardViewer({ words }: FlashcardViewerProps) {
  const t = useTranslations();
  const [currentIndex, setCurrentIndex] = useState(0);
  const [direction, setDirection] = useState(0);
  const [ratings, setRatings] = useState<Record<string, "easy" | "medium" | "hard">>({});
  const [showFlipHint, setShowFlipHint] = useState(false);

  useEffect(() => {
    setShowFlipHint(localStorage.getItem(FLIP_HINT_STORAGE_KEY) !== "1");
  }, []);

  const handleFlip = () => {
    if (!showFlipHint) return;
    localStorage.setItem(FLIP_HINT_STORAGE_KEY, "1");
    setShowFlipHint(false);
  };

  const handlePlayAudio = () => {
    const wordId = words[currentIndex]?.id;
    if (wordId) void StreamAudio(wordId);
  };

  const handleSwipe = (swipeDirection: "left" | "right") => {
    if (swipeDirection === "right" && currentIndex < words.length - 1) {
      setDirection(1);
      setCurrentIndex((prev) => prev + 1);
    } else if (swipeDirection === "left" && currentIndex > 0) {
      setDirection(-1);
      setCurrentIndex((prev) => prev - 1);
    }
  };

  const handleRating = (difficulty: "easy" | "medium" | "hard") => {
    setRatings((prev) => ({
      ...prev,
      [words[currentIndex].id]: difficulty,
    }));
  };

  const navigate = (dir: "prev" | "next") => {
    if (dir === "next" && currentIndex < words.length - 1) {
      setDirection(1);
      setCurrentIndex((prev) => prev + 1);
    } else if (dir === "prev" && currentIndex > 0) {
      setDirection(-1);
      setCurrentIndex((prev) => prev - 1);
    }
  };

  const mapImportanceToRating = (importanceId: number): "easy" | "medium" | "hard" | undefined => {
    if (importanceId === 1) return "easy";
    if (importanceId === 2) return "medium";
    if (importanceId === 3) return "hard";
    return undefined;
  };

  if (words.length === 0) {
    return (
      <div className="flashcard-viewer">
        <div className="no-words">
          <p className="no-words-text">{t('courses.noFlashcards')}</p>
        </div>
      </div>
    );
  }

  const currentWord = words[currentIndex];
  const cardData = {
    id: parseInt(currentWord.id) || 0,
    title: currentWord.name,
    description: currentWord.language || "",
    backContent: currentWord.translation || t('courses.noTranslation'),
  };

  const currentRating = ratings[currentWord.id] || mapImportanceToRating(currentWord.importanceRatingId);

  return (
    <div className="flashcard-viewer">
      <div className="flashcard-instructions">
        {showFlipHint && (
          <p className="flashcard-instructions-text">
            {t('courses.swipeHint')}
          </p>
        )}
        <p className="flashcard-counter">
          {t('courses.cardCount', { current: currentIndex + 1, total: words.length })}
        </p>
      </div>

      <div className="flashcard-cards-container">
        <AnimatePresence initial={false} custom={direction}>
          <SwipeCard
            key={currentWord.id}
            card={cardData}
            difficulty={currentRating}
            onSwipe={handleSwipe}
            onFlip={handleFlip}
            onPlayAudio={handlePlayAudio}
            direction={direction}
          />
        </AnimatePresence>

        <button
          onClick={() => navigate("prev")}
          disabled={currentIndex === 0}
          className="flashcard-nav-button flashcard-nav-button-left"
        >
          <ChevronLeft className="flashcard-icon-nav" />
        </button>

        <button
          onClick={() => navigate("next")}
          disabled={currentIndex === words.length - 1}
          className="flashcard-nav-button flashcard-nav-button-right"
        >
          <ChevronRight className="flashcard-icon-nav" />
        </button>
      </div>

      <div className="flashcard-rating-section">
        <p className="flashcard-rating-label">{t('courses.rateCard')}</p>
        <div className="flashcard-rating-buttons">
          <button
            onClick={() => handleRating("hard")}
            className={`flashcard-rating-button ${
              currentRating === "hard" ? "flashcard-active-hard" : ""
            }`}
            title={t('courses.hard')}
          >
            <ThumbsDown className="flashcard-icon-hard" />
            <span className="flashcard-rating-button-label">{t('courses.hard')}</span>
          </button>
          <button
            onClick={() => handleRating("medium")}
            className={`flashcard-rating-button ${
              currentRating === "medium" ? "flashcard-active-medium" : ""
            }`}
            title={t('courses.medium')}
          >
            <Minus className="flashcard-icon-medium" />
            <span className="flashcard-rating-button-label">{t('courses.medium')}</span>
          </button>
          <button
            onClick={() => handleRating("easy")}
            className={`flashcard-rating-button ${
              currentRating === "easy" ? "flashcard-active-easy" : ""
            }`}
            title={t('courses.easy')}
          >
            <ThumbsUp className="flashcard-icon-easy" />
            <span className="flashcard-rating-button-label">{t('courses.easy')}</span>
          </button>
        </div>
      </div>
    </div>
  );
}
