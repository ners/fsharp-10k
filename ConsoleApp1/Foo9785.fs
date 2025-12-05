namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9785 =
    | Foo of Foo9784
    | Bar

[<RequireQualifiedAccess>]
module Foo9785 =
    let foo: Foo9785 = Foo9785.Foo Foo9784.foo

    let tryGetFoo (foo: Foo9785) : Foo9784 option =
        match foo with
        | Foo9785.Foo foo -> Some foo
        | Foo9785.Bar -> None
