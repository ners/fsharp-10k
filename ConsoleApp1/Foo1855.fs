namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1855 =
    | Foo of Foo1854
    | Bar

[<RequireQualifiedAccess>]
module Foo1855 =
    let foo: Foo1855 = Foo1855.Foo Foo1854.foo

    let tryGetFoo (foo: Foo1855) : Foo1854 option =
        match foo with
        | Foo1855.Foo foo -> Some foo
        | Foo1855.Bar -> None
