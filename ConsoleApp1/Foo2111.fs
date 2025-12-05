namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2111 =
    | Foo of Foo2110
    | Bar

[<RequireQualifiedAccess>]
module Foo2111 =
    let foo: Foo2111 = Foo2111.Foo Foo2110.foo

    let tryGetFoo (foo: Foo2111) : Foo2110 option =
        match foo with
        | Foo2111.Foo foo -> Some foo
        | Foo2111.Bar -> None
