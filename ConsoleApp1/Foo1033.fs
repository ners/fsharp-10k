namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1033 =
    | Foo of Foo1032
    | Bar

[<RequireQualifiedAccess>]
module Foo1033 =
    let foo: Foo1033 = Foo1033.Foo Foo1032.foo

    let tryGetFoo (foo: Foo1033) : Foo1032 option =
        match foo with
        | Foo1033.Foo foo -> Some foo
        | Foo1033.Bar -> None
