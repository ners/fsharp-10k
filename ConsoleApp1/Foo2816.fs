namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2816 =
    | Foo of Foo2815
    | Bar

[<RequireQualifiedAccess>]
module Foo2816 =
    let foo: Foo2816 = Foo2816.Foo Foo2815.foo

    let tryGetFoo (foo: Foo2816) : Foo2815 option =
        match foo with
        | Foo2816.Foo foo -> Some foo
        | Foo2816.Bar -> None
