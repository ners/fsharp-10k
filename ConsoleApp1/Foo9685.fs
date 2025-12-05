namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9685 =
    | Foo of Foo9684
    | Bar

[<RequireQualifiedAccess>]
module Foo9685 =
    let foo: Foo9685 = Foo9685.Foo Foo9684.foo

    let tryGetFoo (foo: Foo9685) : Foo9684 option =
        match foo with
        | Foo9685.Foo foo -> Some foo
        | Foo9685.Bar -> None
