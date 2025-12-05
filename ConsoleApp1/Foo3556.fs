namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3556 =
    | Foo of Foo3555
    | Bar

[<RequireQualifiedAccess>]
module Foo3556 =
    let foo: Foo3556 = Foo3556.Foo Foo3555.foo

    let tryGetFoo (foo: Foo3556) : Foo3555 option =
        match foo with
        | Foo3556.Foo foo -> Some foo
        | Foo3556.Bar -> None
