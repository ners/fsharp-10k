namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3584 =
    | Foo of Foo3583
    | Bar

[<RequireQualifiedAccess>]
module Foo3584 =
    let foo: Foo3584 = Foo3584.Foo Foo3583.foo

    let tryGetFoo (foo: Foo3584) : Foo3583 option =
        match foo with
        | Foo3584.Foo foo -> Some foo
        | Foo3584.Bar -> None
