namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1758 =
    | Foo of Foo1757
    | Bar

[<RequireQualifiedAccess>]
module Foo1758 =
    let foo: Foo1758 = Foo1758.Foo Foo1757.foo

    let tryGetFoo (foo: Foo1758) : Foo1757 option =
        match foo with
        | Foo1758.Foo foo -> Some foo
        | Foo1758.Bar -> None
