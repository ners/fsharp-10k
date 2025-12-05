namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3403 =
    | Foo of Foo3402
    | Bar

[<RequireQualifiedAccess>]
module Foo3403 =
    let foo: Foo3403 = Foo3403.Foo Foo3402.foo

    let tryGetFoo (foo: Foo3403) : Foo3402 option =
        match foo with
        | Foo3403.Foo foo -> Some foo
        | Foo3403.Bar -> None
