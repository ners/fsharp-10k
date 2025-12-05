namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9566 =
    | Foo of Foo9565
    | Bar

[<RequireQualifiedAccess>]
module Foo9566 =
    let foo: Foo9566 = Foo9566.Foo Foo9565.foo

    let tryGetFoo (foo: Foo9566) : Foo9565 option =
        match foo with
        | Foo9566.Foo foo -> Some foo
        | Foo9566.Bar -> None
