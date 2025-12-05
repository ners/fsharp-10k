namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3125 =
    | Foo of Foo3124
    | Bar

[<RequireQualifiedAccess>]
module Foo3125 =
    let foo: Foo3125 = Foo3125.Foo Foo3124.foo

    let tryGetFoo (foo: Foo3125) : Foo3124 option =
        match foo with
        | Foo3125.Foo foo -> Some foo
        | Foo3125.Bar -> None
