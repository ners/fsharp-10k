namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1752 =
    | Foo of Foo1751
    | Bar

[<RequireQualifiedAccess>]
module Foo1752 =
    let foo: Foo1752 = Foo1752.Foo Foo1751.foo

    let tryGetFoo (foo: Foo1752) : Foo1751 option =
        match foo with
        | Foo1752.Foo foo -> Some foo
        | Foo1752.Bar -> None
