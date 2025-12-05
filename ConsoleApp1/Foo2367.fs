namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2367 =
    | Foo of Foo2366
    | Bar

[<RequireQualifiedAccess>]
module Foo2367 =
    let foo: Foo2367 = Foo2367.Foo Foo2366.foo

    let tryGetFoo (foo: Foo2367) : Foo2366 option =
        match foo with
        | Foo2367.Foo foo -> Some foo
        | Foo2367.Bar -> None
