namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2490 =
    | Foo of Foo2489
    | Bar

[<RequireQualifiedAccess>]
module Foo2490 =
    let foo: Foo2490 = Foo2490.Foo Foo2489.foo

    let tryGetFoo (foo: Foo2490) : Foo2489 option =
        match foo with
        | Foo2490.Foo foo -> Some foo
        | Foo2490.Bar -> None
