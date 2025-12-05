namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3581 =
    | Foo of Foo3580
    | Bar

[<RequireQualifiedAccess>]
module Foo3581 =
    let foo: Foo3581 = Foo3581.Foo Foo3580.foo

    let tryGetFoo (foo: Foo3581) : Foo3580 option =
        match foo with
        | Foo3581.Foo foo -> Some foo
        | Foo3581.Bar -> None
