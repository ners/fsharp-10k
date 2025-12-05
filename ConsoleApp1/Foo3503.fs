namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3503 =
    | Foo of Foo3502
    | Bar

[<RequireQualifiedAccess>]
module Foo3503 =
    let foo: Foo3503 = Foo3503.Foo Foo3502.foo

    let tryGetFoo (foo: Foo3503) : Foo3502 option =
        match foo with
        | Foo3503.Foo foo -> Some foo
        | Foo3503.Bar -> None
