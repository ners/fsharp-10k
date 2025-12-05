namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3474 =
    | Foo of Foo3473
    | Bar

[<RequireQualifiedAccess>]
module Foo3474 =
    let foo: Foo3474 = Foo3474.Foo Foo3473.foo

    let tryGetFoo (foo: Foo3474) : Foo3473 option =
        match foo with
        | Foo3474.Foo foo -> Some foo
        | Foo3474.Bar -> None
