"use client";
import React, { useState, useRef } from 'react';
import { useRouter } from 'next/navigation'
import { Form, Button, Container, Row, Col } from 'react-bootstrap';
import { CompleteUserRegistration as CompleteRegistration } from '@/utils/Controllers/SecurityController'
import {IsValidPassword, IsValidEmail} from "@/utils/Security/Validators";
import FeedbackView from '@/components/Feedback/FeedbackView';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import {ConfirmationModel} from '@/utils/Models/models';
import { LanguageEnum } from '@/utils/Models/Enums';
import Link from 'next/link';

export default function CompleteUserRegistration() {

    const router = useRouter()
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [password, setPassword] = useState('');
    const [confirmPassword, setConfirPassword] = useState('');
    const [step, setStep] = useState<'password' | 'language'>('password');
    const [languageFromId, setLanguageFromId] = useState<number>(LanguageEnum.Spanish);
    const [languageToId, setLanguageToId] = useState<number>(LanguageEnum.English);
    const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

    const showFeedback = (title: string, body:string, onClick?: Function) => {
        if (feedbackViewRef.current) {

            setfbhTitle(title);
            setfbhBody(body);
            setOnFeedBackViewClick(() => onClick); 

            feedbackViewRef.current.open();
        }
    };

    const isSupportedPair = (fromId: number, toId: number) =>
        toId === LanguageEnum.English
        && (fromId === LanguageEnum.Spanish || fromId === LanguageEnum.Albanian);

    const validateRegistrationLink = () => {
        if(IsValidPassword(password) == false || IsValidPassword(confirmPassword) == false) {
            showFeedback("Invalid Password", "Please make sure that the password contains a capital letter and a symbol.");
            return null;
        }

        if(password != confirmPassword) {
            showFeedback("Passwords don't match", "Please make sure both passwords are the same.");
            return null;
        }

        const searchParams = new URLSearchParams(window.location.search);
        const token:string = searchParams.get('token') || '';
        const email:string = searchParams.get('email') || '';

        if(token.length < 1) {
            showFeedback("Invalid Token", "The token provided is invalid or has expired. Please request a new one.");
            return null;
        }

        if(IsValidEmail(email) == false) {
            showFeedback("Invalid Link", "This link is invalid or has expired. Please request a new one.");
            return null;
        }

        return { token, email };
    };

    const handlePasswordConfirm = (event:any) => {
        event.preventDefault();

        if (validateRegistrationLink() == null)
            return;

        setStep('language');
    };

    const handleCreateAccount = (event:any) => {
        event.preventDefault();

        try {
            const link = validateRegistrationLink();
            if (link == null)
                return;

            if (isSupportedPair(languageFromId, languageToId) == false) {
                showFeedback("Unsupported languages", "Please choose Spanish to English or Albanian to English.");
                return;
            }

            const data: ConfirmationModel = {
                "password": password,
                "confirmPassword": confirmPassword,
                "token": link.token,
                "email": link.email,
                "languageFromId": languageFromId,
                "languageToId": languageToId
            };

            setLoading(true);
            CompleteRegistration(data)
                .then(isSuccessfull => {

                    if(isSuccessfull) {

                        let fun = () => {
                            router.push('/', { scroll: false });
                        };

                        showFeedback("Success", "Your new account has been created successfully", fun);

                    }else{
                        showFeedback("Error", "Something went wrong the request cannot be completed at this time. "
                            + "If you already created an account please reset your password");
                    }

                    setLoading(false);
                }).catch(e => {
                    setLoading(false);
                    showFeedback("Error", "The server was unable to complete your request. Please try again later.");
                });

        } catch (error) {
            console.error('Error making API call:', error);
        }
    };

    return (
        <Container>
            <Row className="justify-content-md-center mt-5">
                <Col xs={12} md={6}>
                    <h2 className="mainTxt text-center mb-4">User Registration</h2>

                    {step == 'password' && (
                        <>
                            <Form.Control
                                type="password"
                                placeholder="Password"
                                className='mainTxt'
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                            />

                            <br/>
                            <Form.Control
                                type="password"
                                placeholder="Confirm Password"
                                className='mainTxt'
                                value={confirmPassword}
                                onChange={(e) => setConfirPassword(e.target.value)}
                            />

                            <br/>
                            <Button variant="primary" type="submit" className="mainBtn w-100" onClick={handlePasswordConfirm}> Confirm </Button>
                        </>
                    )}

                    {step == 'language' && (
                        <>
                            <Form.Label className="mainTxt">Language I know:</Form.Label>
                            <Form.Select
                                className="mainTxt"
                                value={languageFromId}
                                onChange={(e) => setLanguageFromId(Number(e.target.value))}
                            >
                                <option value={LanguageEnum.Spanish}>Spanish</option>
                                <option value={LanguageEnum.Albanian}>Albanian</option>
                            </Form.Select>

                            <br/>
                            <Form.Label className="mainTxt">Language I want to learn:</Form.Label>
                            <Form.Select
                                className="mainTxt"
                                value={languageToId}
                                onChange={(e) => setLanguageToId(Number(e.target.value))}
                            >
                                <option value={LanguageEnum.English}>English</option>
                            </Form.Select>

                            <br/>
                            <Button variant="primary" type="submit" className="mainBtn w-100" onClick={handleCreateAccount}> Confirm </Button>
                        </>
                    )}

                    <hr/>
                    <div className="center">
                        <Link href="/" className='mainTxt hyperLink'>Sign in</Link>
                    </div>
                </Col>
            </Row>

            {loading && <SpinnerOverlay />}
           <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
        </Container>
    );
};
