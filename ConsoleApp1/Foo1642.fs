namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1642 =
    | Foo of Foo1641
    | Bar

[<RequireQualifiedAccess>]
module Foo1642 =
    let foo: Foo1642 = Foo1642.Foo Foo1641.foo

    let tryGetFoo (foo: Foo1642) : Foo1641 option =
        match foo with
        | Foo1642.Foo foo -> Some foo
        | Foo1642.Bar -> None
