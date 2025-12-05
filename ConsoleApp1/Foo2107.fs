namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2107 =
    | Foo of Foo2106
    | Bar

[<RequireQualifiedAccess>]
module Foo2107 =
    let foo: Foo2107 = Foo2107.Foo Foo2106.foo

    let tryGetFoo (foo: Foo2107) : Foo2106 option =
        match foo with
        | Foo2107.Foo foo -> Some foo
        | Foo2107.Bar -> None
