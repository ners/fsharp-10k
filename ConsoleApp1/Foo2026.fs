namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2026 =
    | Foo of Foo2025
    | Bar

[<RequireQualifiedAccess>]
module Foo2026 =
    let foo: Foo2026 = Foo2026.Foo Foo2025.foo

    let tryGetFoo (foo: Foo2026) : Foo2025 option =
        match foo with
        | Foo2026.Foo foo -> Some foo
        | Foo2026.Bar -> None
