namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2124 =
    | Foo of Foo2123
    | Bar

[<RequireQualifiedAccess>]
module Foo2124 =
    let foo: Foo2124 = Foo2124.Foo Foo2123.foo

    let tryGetFoo (foo: Foo2124) : Foo2123 option =
        match foo with
        | Foo2124.Foo foo -> Some foo
        | Foo2124.Bar -> None
