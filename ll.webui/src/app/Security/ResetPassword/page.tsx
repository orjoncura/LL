"use client";
import React, {useState, useRef} from 'react';
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl';
import {Button, Col, Container, Form, Row} from "react-bootstrap";
import { ResetPassword as Reset } from '@/utils/Controllers/SecurityController'
import {getEnv} from '@/utils/Models/EnvironmentVariables';
import {IsValidEmail} from "@/utils/Security/Validators";
import FeedbackView from '../../../components/Feedback/FeedbackView';
import SpinnerOverlay from '../../../components/Spinner/SpinnerOverlay';

const applicationName = getEnv().Application_Name || '';

export default function ResetPassword() {

    const router = useRouter()
    const t = useTranslations();
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

    const [email, setEmail] = useState('');
    
    const showFeedback = (title: string, body:string, onClick?: Function) => {
        if (feedbackViewRef.current) {

            setfbhTitle(title);
            setfbhBody(body);
            setOnFeedBackViewClick(() => onClick); 

            feedbackViewRef.current.open();
        }
    };

    const handleSubmit = (event:any) => {
        event.preventDefault();

        try {
            if(IsValidEmail(email)) {

                setLoading(true);
                Reset(email)
                    .then(isSuccessfull => { 

                        if(isSuccessfull) {

                            let fun = () => {
                                router.push('/', { scroll: false }); 
                            };

                            showFeedback(t('common.success'), t('reset.successBody'), fun);
                            
                        }else{
                            showFeedback(t('common.error'), t('common.requestError'));
                        }
                        
                        setLoading(false);
                    }).catch(e => { 
                        setLoading(false); 
                        showFeedback(t('common.error'), t('common.serverError'));
                    });
            }else {
                showFeedback(t('reset.invalidEmail'), t('reset.invalidEmailBody')); 
            }
        } catch (error) {
            console.error('Error making API call:', error);
        }
    };
    
    return (
        <Container className='mainTxt'>
            <Row className="justify-content-md-center mt-5">
                <Col xs={12} md={6}>
                    <h2 className="mainTxt text-center mb-4">{applicationName}</h2>

                    <Form.Control
                        type="email"
                        placeholder={t('reset.email')}
                        className='mainTxt'
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                    />
                    
                    <br/>
                    <Button variant="success" type="submit" className="mainTxt w-100" onClick={handleSubmit}> {t('common.submit')} </Button>
                </Col>
            </Row>

            {loading && <SpinnerOverlay />}
            <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />

        </Container>
    );
};
