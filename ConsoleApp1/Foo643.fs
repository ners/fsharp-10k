namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo643 =
    | Foo of Foo642
    | Bar

[<RequireQualifiedAccess>]
module Foo643 =
    let foo: Foo643 = Foo643.Foo Foo642.foo

    let tryGetFoo (foo: Foo643) : Foo642 option =
        match foo with
        | Foo643.Foo foo -> Some foo
        | Foo643.Bar -> None
