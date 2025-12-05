namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1026 =
    | Foo of Foo1025
    | Bar

[<RequireQualifiedAccess>]
module Foo1026 =
    let foo: Foo1026 = Foo1026.Foo Foo1025.foo

    let tryGetFoo (foo: Foo1026) : Foo1025 option =
        match foo with
        | Foo1026.Foo foo -> Some foo
        | Foo1026.Bar -> None
