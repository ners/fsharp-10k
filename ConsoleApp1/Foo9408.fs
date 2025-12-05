namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9408 =
    | Foo of Foo9407
    | Bar

[<RequireQualifiedAccess>]
module Foo9408 =
    let foo: Foo9408 = Foo9408.Foo Foo9407.foo

    let tryGetFoo (foo: Foo9408) : Foo9407 option =
        match foo with
        | Foo9408.Foo foo -> Some foo
        | Foo9408.Bar -> None
