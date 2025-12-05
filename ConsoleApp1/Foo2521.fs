namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2521 =
    | Foo of Foo2520
    | Bar

[<RequireQualifiedAccess>]
module Foo2521 =
    let foo: Foo2521 = Foo2521.Foo Foo2520.foo

    let tryGetFoo (foo: Foo2521) : Foo2520 option =
        match foo with
        | Foo2521.Foo foo -> Some foo
        | Foo2521.Bar -> None
