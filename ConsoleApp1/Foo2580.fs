namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2580 =
    | Foo of Foo2579
    | Bar

[<RequireQualifiedAccess>]
module Foo2580 =
    let foo: Foo2580 = Foo2580.Foo Foo2579.foo

    let tryGetFoo (foo: Foo2580) : Foo2579 option =
        match foo with
        | Foo2580.Foo foo -> Some foo
        | Foo2580.Bar -> None
