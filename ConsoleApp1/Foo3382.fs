namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3382 =
    | Foo of Foo3381
    | Bar

[<RequireQualifiedAccess>]
module Foo3382 =
    let foo: Foo3382 = Foo3382.Foo Foo3381.foo

    let tryGetFoo (foo: Foo3382) : Foo3381 option =
        match foo with
        | Foo3382.Foo foo -> Some foo
        | Foo3382.Bar -> None
