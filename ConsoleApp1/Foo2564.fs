namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2564 =
    | Foo of Foo2563
    | Bar

[<RequireQualifiedAccess>]
module Foo2564 =
    let foo: Foo2564 = Foo2564.Foo Foo2563.foo

    let tryGetFoo (foo: Foo2564) : Foo2563 option =
        match foo with
        | Foo2564.Foo foo -> Some foo
        | Foo2564.Bar -> None
