namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo795 =
    | Foo of Foo794
    | Bar

[<RequireQualifiedAccess>]
module Foo795 =
    let foo: Foo795 = Foo795.Foo Foo794.foo

    let tryGetFoo (foo: Foo795) : Foo794 option =
        match foo with
        | Foo795.Foo foo -> Some foo
        | Foo795.Bar -> None
