namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2125 =
    | Foo of Foo2124
    | Bar

[<RequireQualifiedAccess>]
module Foo2125 =
    let foo: Foo2125 = Foo2125.Foo Foo2124.foo

    let tryGetFoo (foo: Foo2125) : Foo2124 option =
        match foo with
        | Foo2125.Foo foo -> Some foo
        | Foo2125.Bar -> None
