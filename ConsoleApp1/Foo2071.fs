namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2071 =
    | Foo of Foo2070
    | Bar

[<RequireQualifiedAccess>]
module Foo2071 =
    let foo: Foo2071 = Foo2071.Foo Foo2070.foo

    let tryGetFoo (foo: Foo2071) : Foo2070 option =
        match foo with
        | Foo2071.Foo foo -> Some foo
        | Foo2071.Bar -> None
