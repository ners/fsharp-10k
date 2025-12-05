namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3980 =
    | Foo of Foo3979
    | Bar

[<RequireQualifiedAccess>]
module Foo3980 =
    let foo: Foo3980 = Foo3980.Foo Foo3979.foo

    let tryGetFoo (foo: Foo3980) : Foo3979 option =
        match foo with
        | Foo3980.Foo foo -> Some foo
        | Foo3980.Bar -> None
