namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1842 =
    | Foo of Foo1841
    | Bar

[<RequireQualifiedAccess>]
module Foo1842 =
    let foo: Foo1842 = Foo1842.Foo Foo1841.foo

    let tryGetFoo (foo: Foo1842) : Foo1841 option =
        match foo with
        | Foo1842.Foo foo -> Some foo
        | Foo1842.Bar -> None
