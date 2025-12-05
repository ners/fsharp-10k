namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1860 =
    | Foo of Foo1859
    | Bar

[<RequireQualifiedAccess>]
module Foo1860 =
    let foo: Foo1860 = Foo1860.Foo Foo1859.foo

    let tryGetFoo (foo: Foo1860) : Foo1859 option =
        match foo with
        | Foo1860.Foo foo -> Some foo
        | Foo1860.Bar -> None
