namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9849 =
    | Foo of Foo9848
    | Bar

[<RequireQualifiedAccess>]
module Foo9849 =
    let foo: Foo9849 = Foo9849.Foo Foo9848.foo

    let tryGetFoo (foo: Foo9849) : Foo9848 option =
        match foo with
        | Foo9849.Foo foo -> Some foo
        | Foo9849.Bar -> None
