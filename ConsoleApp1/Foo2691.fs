namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2691 =
    | Foo of Foo2690
    | Bar

[<RequireQualifiedAccess>]
module Foo2691 =
    let foo: Foo2691 = Foo2691.Foo Foo2690.foo

    let tryGetFoo (foo: Foo2691) : Foo2690 option =
        match foo with
        | Foo2691.Foo foo -> Some foo
        | Foo2691.Bar -> None
