namespace DelegatesAndEvents;

public class WhatEverIWant
{
    public TOutput DoIt<TInput, TOutput>(TInput source, Func<TInput, TOutput> func)
    {
        TOutput result = func(source);
        return result;
    }
}