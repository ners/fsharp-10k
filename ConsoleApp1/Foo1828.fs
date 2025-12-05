namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1828 =
    | Foo of Foo1827
    | Bar

[<RequireQualifiedAccess>]
module Foo1828 =
    let foo: Foo1828 = Foo1828.Foo Foo1827.foo

    let tryGetFoo (foo: Foo1828) : Foo1827 option =
        match foo with
        | Foo1828.Foo foo -> Some foo
        | Foo1828.Bar -> None
