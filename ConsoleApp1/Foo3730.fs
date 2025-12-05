namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3730 =
    | Foo of Foo3729
    | Bar

[<RequireQualifiedAccess>]
module Foo3730 =
    let foo: Foo3730 = Foo3730.Foo Foo3729.foo

    let tryGetFoo (foo: Foo3730) : Foo3729 option =
        match foo with
        | Foo3730.Foo foo -> Some foo
        | Foo3730.Bar -> None
