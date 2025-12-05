namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9659 =
    | Foo of Foo9658
    | Bar

[<RequireQualifiedAccess>]
module Foo9659 =
    let foo: Foo9659 = Foo9659.Foo Foo9658.foo

    let tryGetFoo (foo: Foo9659) : Foo9658 option =
        match foo with
        | Foo9659.Foo foo -> Some foo
        | Foo9659.Bar -> None
