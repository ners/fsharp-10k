namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9722 =
    | Foo of Foo9721
    | Bar

[<RequireQualifiedAccess>]
module Foo9722 =
    let foo: Foo9722 = Foo9722.Foo Foo9721.foo

    let tryGetFoo (foo: Foo9722) : Foo9721 option =
        match foo with
        | Foo9722.Foo foo -> Some foo
        | Foo9722.Bar -> None
