namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6439 =
    | Foo of Foo6438
    | Bar

[<RequireQualifiedAccess>]
module Foo6439 =
    let foo: Foo6439 = Foo6439.Foo Foo6438.foo

    let tryGetFoo (foo: Foo6439) : Foo6438 option =
        match foo with
        | Foo6439.Foo foo -> Some foo
        | Foo6439.Bar -> None
