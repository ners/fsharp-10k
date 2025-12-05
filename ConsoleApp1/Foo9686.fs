namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9686 =
    | Foo of Foo9685
    | Bar

[<RequireQualifiedAccess>]
module Foo9686 =
    let foo: Foo9686 = Foo9686.Foo Foo9685.foo

    let tryGetFoo (foo: Foo9686) : Foo9685 option =
        match foo with
        | Foo9686.Foo foo -> Some foo
        | Foo9686.Bar -> None
