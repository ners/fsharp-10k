namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1720 =
    | Foo of Foo1719
    | Bar

[<RequireQualifiedAccess>]
module Foo1720 =
    let foo: Foo1720 = Foo1720.Foo Foo1719.foo

    let tryGetFoo (foo: Foo1720) : Foo1719 option =
        match foo with
        | Foo1720.Foo foo -> Some foo
        | Foo1720.Bar -> None
