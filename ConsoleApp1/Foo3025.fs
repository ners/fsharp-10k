namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3025 =
    | Foo of Foo3024
    | Bar

[<RequireQualifiedAccess>]
module Foo3025 =
    let foo: Foo3025 = Foo3025.Foo Foo3024.foo

    let tryGetFoo (foo: Foo3025) : Foo3024 option =
        match foo with
        | Foo3025.Foo foo -> Some foo
        | Foo3025.Bar -> None
