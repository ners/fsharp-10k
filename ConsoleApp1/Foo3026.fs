namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3026 =
    | Foo of Foo3025
    | Bar

[<RequireQualifiedAccess>]
module Foo3026 =
    let foo: Foo3026 = Foo3026.Foo Foo3025.foo

    let tryGetFoo (foo: Foo3026) : Foo3025 option =
        match foo with
        | Foo3026.Foo foo -> Some foo
        | Foo3026.Bar -> None
