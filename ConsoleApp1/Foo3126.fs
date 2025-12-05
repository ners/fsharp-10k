namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3126 =
    | Foo of Foo3125
    | Bar

[<RequireQualifiedAccess>]
module Foo3126 =
    let foo: Foo3126 = Foo3126.Foo Foo3125.foo

    let tryGetFoo (foo: Foo3126) : Foo3125 option =
        match foo with
        | Foo3126.Foo foo -> Some foo
        | Foo3126.Bar -> None
