namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2027 =
    | Foo of Foo2026
    | Bar

[<RequireQualifiedAccess>]
module Foo2027 =
    let foo: Foo2027 = Foo2027.Foo Foo2026.foo

    let tryGetFoo (foo: Foo2027) : Foo2026 option =
        match foo with
        | Foo2027.Foo foo -> Some foo
        | Foo2027.Bar -> None
