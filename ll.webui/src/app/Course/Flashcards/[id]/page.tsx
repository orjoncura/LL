"use client"
 
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import { FlashcardViewer } from "@/components/Courses/Flashcards";
import FeedbackView from '@/components/Feedback/FeedbackView';

import { useState, useEffect, useRef } from 'react';
import { GetCourseWords, MarkModuleAsComplete } from '@/utils/Controllers/CourseController'
import { WordViewModel } from '@/utils/Models/models';
import { useRouter, useParams } from 'next/navigation';

export default function FlashcardsPage()  {
  
    const feedbackViewRef = useRef<any>(null); 
    const [wordViewModels, setWordViewModels] = useState<WordViewModel[]>([]);  
    const [selectedCourse, setSelectedCourse] = useState<string>("");    
    const [ready, setReady] = useState(false);
    const [loading, setLoading] = useState(false); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

    const params = useParams<{ id: string; }>()
    const router = useRouter();

    const showFeedback = (title: string, body:string, onClick?: Function) => {
        if (feedbackViewRef.current) {

            setfbhTitle(title);
            setfbhBody(body);
            setOnFeedBackViewClick(() => onClick); 

            feedbackViewRef.current.open();
        }
    };
    
    const OnComplete = async () => {
        
        setLoading(true);
        MarkModuleAsComplete(params.id)
        .catch(() => showFeedback("Error", "Something went wrong - Please try again later."))
        .finally(() => {router.back(); setLoading(false); });

    };

    useEffect(() => {
        let cancelled = false;
        setLoading(true);

        const text = localStorage.getItem("SelectedCourse") || "";
        if (text == "")
            router.push(`/Course/CourseList`);

        setSelectedCourse(text);

        GetCourseWords(params.id)
            .then((words: WordViewModel[]) => {
                if (cancelled || words == null)
                    return;

                const unique = words.filter((word, index, array) =>
                    array.findIndex(item => item.id === word.id) === index);

                setWordViewModels(unique);
            })
            .finally(() => {
                if (!cancelled) {
                    setLoading(false);
                    setReady(true);
                }
            });

        return () => {
            cancelled = true;
        };
    }, [params.id]);

    return (
        <div>
            <Navbar /> 
            {ready && (<FlashcardViewer words={wordViewModels} />)}
            <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
            {loading && <SpinnerOverlay />}
        </div>
    );
}