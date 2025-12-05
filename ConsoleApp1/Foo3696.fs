namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3696 =
    | Foo of Foo3695
    | Bar

[<RequireQualifiedAccess>]
module Foo3696 =
    let foo: Foo3696 = Foo3696.Foo Foo3695.foo

    let tryGetFoo (foo: Foo3696) : Foo3695 option =
        match foo with
        | Foo3696.Foo foo -> Some foo
        | Foo3696.Bar -> None
