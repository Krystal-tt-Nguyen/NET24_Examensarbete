/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { BerryQuantityDto } from '../models/BerryQuantityDto';
import type { BerryTypeDto } from '../models/BerryTypeDto';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class BerryService {
    /**
     * @returns BerryTypeDto OK
     * @throws ApiError
     */
    public static getApiBerryGetBerryTypes(): CancelablePromise<Array<BerryTypeDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Berry/GetBerryTypes',
        });
    }
    /**
     * @returns BerryQuantityDto OK
     * @throws ApiError
     */
    public static getApiBerryGetBerryQuantityTypes(): CancelablePromise<Array<BerryQuantityDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Berry/GetBerryQuantityTypes',
        });
    }
}
