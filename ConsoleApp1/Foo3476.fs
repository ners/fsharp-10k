namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3476 =
    | Foo of Foo3475
    | Bar

[<RequireQualifiedAccess>]
module Foo3476 =
    let foo: Foo3476 = Foo3476.Foo Foo3475.foo

    let tryGetFoo (foo: Foo3476) : Foo3475 option =
        match foo with
        | Foo3476.Foo foo -> Some foo
        | Foo3476.Bar -> None
