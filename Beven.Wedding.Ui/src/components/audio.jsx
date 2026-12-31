import { useEffect, useRef, useState } from "react";
import './audio.css';

const Audio = () => {
    const audioRef = useRef(null);
    const [isPlaying, setIsPlaying] = useState(false);

    useEffect(() => {
        const audio = audioRef.current;
        if (!audio) return;

        audio.volume = 0.15;

        let cancelled = false;

        const cleanup = () => {
            window.removeEventListener("pointerdown", unlock);
            window.removeEventListener("keydown", unlock);
        };

        const unlock = () => {
            if (cancelled) return;
            audio
                .play()
                .then(() => {
                    if (!cancelled) setIsPlaying(true);
                    cleanup();
                })
                .catch(() => {});
        };

        audio
            .play()
            .then(() => {
                if (!cancelled) setIsPlaying(true);
            })
            .catch(() => {
                window.addEventListener("pointerdown", unlock, { passive: true });
                window.addEventListener("keydown", unlock);
            });

        return () => {
            cancelled = true;
            cleanup();
        };
    }, []);

    const toggle = () =>
    {
        const audio = audioRef.current;

        if (!audio) return;

        if (audio.paused)
        {
            audio.play().then(() => setIsPlaying(true)).catch(() => {});
        }
        else
        {
            audio.pause();
            setIsPlaying(false);
        }
    };

    return (
        <>
            <audio ref={audioRef} src="/vice-city-estoy-aqui.wav" preload="auto" />
            <button type="button" className="audio-float-btn" onClick={toggle}>
                {isPlaying ? "❚❚" : "▶"}
            </button>
        </>
    );
};

export default Audio;