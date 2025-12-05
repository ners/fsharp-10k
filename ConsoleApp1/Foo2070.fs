namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2070 =
    | Foo of Foo2069
    | Bar

[<RequireQualifiedAccess>]
module Foo2070 =
    let foo: Foo2070 = Foo2070.Foo Foo2069.foo

    let tryGetFoo (foo: Foo2070) : Foo2069 option =
        match foo with
        | Foo2070.Foo foo -> Some foo
        | Foo2070.Bar -> None
