namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2092 =
    | Foo of Foo2091
    | Bar

[<RequireQualifiedAccess>]
module Foo2092 =
    let foo: Foo2092 = Foo2092.Foo Foo2091.foo

    let tryGetFoo (foo: Foo2092) : Foo2091 option =
        match foo with
        | Foo2092.Foo foo -> Some foo
        | Foo2092.Bar -> None
