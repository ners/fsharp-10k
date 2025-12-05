namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9439 =
    | Foo of Foo9438
    | Bar

[<RequireQualifiedAccess>]
module Foo9439 =
    let foo: Foo9439 = Foo9439.Foo Foo9438.foo

    let tryGetFoo (foo: Foo9439) : Foo9438 option =
        match foo with
        | Foo9439.Foo foo -> Some foo
        | Foo9439.Bar -> None
