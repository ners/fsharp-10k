namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1824 =
    | Foo of Foo1823
    | Bar

[<RequireQualifiedAccess>]
module Foo1824 =
    let foo: Foo1824 = Foo1824.Foo Foo1823.foo

    let tryGetFoo (foo: Foo1824) : Foo1823 option =
        match foo with
        | Foo1824.Foo foo -> Some foo
        | Foo1824.Bar -> None
