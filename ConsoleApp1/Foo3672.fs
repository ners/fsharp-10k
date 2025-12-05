namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3672 =
    | Foo of Foo3671
    | Bar

[<RequireQualifiedAccess>]
module Foo3672 =
    let foo: Foo3672 = Foo3672.Foo Foo3671.foo

    let tryGetFoo (foo: Foo3672) : Foo3671 option =
        match foo with
        | Foo3672.Foo foo -> Some foo
        | Foo3672.Bar -> None
