"use client";
import React, { useState, useRef } from 'react';
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl';
import { Form, Button, Container, Row, Col } from 'react-bootstrap';
import { CompletePasswordReset } from '@/utils/Controllers/SecurityController'
import {IsValidPassword, IsValidEmail} from "@/utils/Security/Validators";
import FeedbackView from '@/components/Feedback/FeedbackView';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import {ConfirmationModel} from '@/utils/Models/models';
import Link from 'next/link';

export default function CompleteResetPassword() {

    const router = useRouter()
    const t = useTranslations();
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [password, setPassword] = useState('');
    const [confirmPassword, setConfirPassword] = useState('');
    const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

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
              if(IsValidPassword(password) == false || IsValidPassword(confirmPassword) == false) {

                showFeedback(t('registration.invalidPassword'), t('registration.invalidPasswordBody')); 
                return;
              }

              if(password != confirmPassword) {

                  showFeedback(t('registration.passwordsDontMatch'), t('registration.passwordsDontMatchBody')); 
                  return;
              }
            
              const searchParams = new URLSearchParams(window.location.search);
              let token:string = searchParams.get('token') || '';
              let email:string = searchParams.get('email') || '';

              if(token.length < 1) {

                showFeedback(t('registration.invalidToken'), t('registration.invalidTokenBody'));
                return;
              }
              
              if(IsValidEmail(email) == false) {

                showFeedback(t('registration.invalidLink'), t('registration.invalidLinkBody'));
                return;
              }

              const data: ConfirmationModel = {
                "password": password,
                "confirmPassword": confirmPassword,
                "token": token,
                "email": email
              };
              
              setLoading(true);
              CompletePasswordReset(data)
                .then(isSuccessfull => { 
                  if(isSuccessfull) {

                      let fun = () => {
                          router.push('/', { scroll: false }); 
                        };

                      showFeedback(t('common.success'), t('reset.passwordReset'), fun);
                      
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
                  <h2 className="mainTxt text-center mb-4">{t('reset.completeTitle')}</h2>
    
                  <Form.Control
                      type="password"
                      placeholder={t('common.password')}
                      className='mainTxt'
                      value={password}
                      onChange={(e) => setPassword(e.target.value)}
                  />
                  
                  <br/>
                  <Form.Control
                      type="password"
                      placeholder={t('common.confirmPassword')}
                      className='mainTxt'
                      value={confirmPassword}
                      onChange={(e) => setConfirPassword(e.target.value)}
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
          <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
      </Container>
    );
};
