namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1667 =
    | Foo of Foo1666
    | Bar

[<RequireQualifiedAccess>]
module Foo1667 =
    let foo: Foo1667 = Foo1667.Foo Foo1666.foo

    let tryGetFoo (foo: Foo1667) : Foo1666 option =
        match foo with
        | Foo1667.Foo foo -> Some foo
        | Foo1667.Bar -> None
