/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class TestService {
    /**
     * @returns string OK
     * @throws ApiError
     */
    public static getApiTestGetTestAutoGenApi(): CancelablePromise<string> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Test/GetTestAutoGenApi',
        });
    }
    /**
     * @returns string OK
     * @throws ApiError
     */
    public static getApiTestTestAutomatedCodeGen(): CancelablePromise<string> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Test/TestAutomatedCodeGen',
        });
    }
    /**
     * @returns string OK
     * @throws ApiError
     */
    public static getApiTestTest(): CancelablePromise<string> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Test/TEST',
        });
    }
    /**
     * @returns string OK
     * @throws ApiError
     */
    public static getApiTestFinalTest(): CancelablePromise<string> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Test/FinalTest',
        });
    }
}
