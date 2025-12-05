namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3402 =
    | Foo of Foo3401
    | Bar

[<RequireQualifiedAccess>]
module Foo3402 =
    let foo: Foo3402 = Foo3402.Foo Foo3401.foo

    let tryGetFoo (foo: Foo3402) : Foo3401 option =
        match foo with
        | Foo3402.Foo foo -> Some foo
        | Foo3402.Bar -> None
