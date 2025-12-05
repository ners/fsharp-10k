namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9643 =
    | Foo of Foo9642
    | Bar

[<RequireQualifiedAccess>]
module Foo9643 =
    let foo: Foo9643 = Foo9643.Foo Foo9642.foo

    let tryGetFoo (foo: Foo9643) : Foo9642 option =
        match foo with
        | Foo9643.Foo foo -> Some foo
        | Foo9643.Bar -> None
