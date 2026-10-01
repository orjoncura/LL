"use client";
import React, {useState, useRef} from 'react';
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl';
import {Button, Col, Container, Form, Row} from "react-bootstrap";
import { RegisterUser as Register } from '@/utils/Controllers/SecurityController'
import {IsValidEmail} from "@/utils/Security/Validators";
import FeedbackView from '../../../components/Feedback/FeedbackView';
import SpinnerOverlay from '../../../components/Spinner/SpinnerOverlay';
import Link from 'next/link';

export default function RegisterUser() {

    const router = useRouter()
    const t = useTranslations();
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [onModalClick, setOnModalClick] = useState<(() => void) | undefined>(undefined);
    const [email, setEmail] = useState('');
    const [confirmEmail, setConfirmEmail] = useState('');
    
    const showFeedback = (title: string, body:string, onClick?: Function) => {
        if (feedbackViewRef.current) {

            setfbhTitle(title);
            setfbhBody(body);
            setOnModalClick(() => onClick); 

            feedbackViewRef.current.open();
        }
    };

    const handleSubmit = (event:any) => {

        console.log("Creating new account...");
        event.preventDefault();

        try {

                if(IsValidEmail(email) == false || IsValidEmail(confirmEmail) == false) {

                    showFeedback(t('register.invalidEmail'), t('register.invalidEmailBody')); 
                    return;
                }

                if(email != confirmEmail) {

                    showFeedback(t('register.emailsDontMatch'), t('register.emailsDontMatchBody')); 
                    return;
                }

                setLoading(true);
                Register(email, confirmEmail)
                    .then(isSuccessfull => { 
                            if(isSuccessfull) {

                                let fun = () => {
                                    router.push('/', { scroll: false }); 
                                    };

                                showFeedback(t('common.success'), t('register.successBody'), fun);
                                
                            }else{
                                showFeedback(t('common.error'), t('common.requestError'))
                            }
                        
                            setLoading(false);
                        }).catch(e => { 
                            setLoading(false); 
                            showFeedback(t('common.error'), t('common.serverError'));
                        });
            
        } catch (error) {
            console.error('Error making API call:', error);
        }
    };
    
    return (
        <Container>
            <Row className="justify-content-md-center mt-5">
                <Col xs={12} md={6}>
                    <h2 className="mainTxt text-center mb-4">{t('register.title')}</h2>

                    <Form.Control
                        type="email"
                        placeholder={t('register.email')}
                        className='mainTxt'
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                    />
                    
                    <br/>
                    <Form.Control
                        type="email"
                        placeholder={t('register.confirmEmail')}
                        className='mainTxt'
                        value={confirmEmail}
                        onChange={(e) => setConfirmEmail(e.target.value)}
                    />

                    <br/>
                    <Button variant="primary" type="submit" className="mainBtn w-100" onClick={handleSubmit}> {t('common.confirm')} </Button>

                    <hr/>
                    <div className="center">
                        <Link href="/" className='mainTxt hyperLink'>{t('common.signIn')}</Link>
                    </div>
                </Col>
            </Row>

            {loading && <SpinnerOverlay />}
            <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onModalClick} />

        </Container>
    );
};
