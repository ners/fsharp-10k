namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9365 =
    | Foo of Foo9364
    | Bar

[<RequireQualifiedAccess>]
module Foo9365 =
    let foo: Foo9365 = Foo9365.Foo Foo9364.foo

    let tryGetFoo (foo: Foo9365) : Foo9364 option =
        match foo with
        | Foo9365.Foo foo -> Some foo
        | Foo9365.Bar -> None
