namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1846 =
    | Foo of Foo1845
    | Bar

[<RequireQualifiedAccess>]
module Foo1846 =
    let foo: Foo1846 = Foo1846.Foo Foo1845.foo

    let tryGetFoo (foo: Foo1846) : Foo1845 option =
        match foo with
        | Foo1846.Foo foo -> Some foo
        | Foo1846.Bar -> None
