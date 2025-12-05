namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2672 =
    | Foo of Foo2671
    | Bar

[<RequireQualifiedAccess>]
module Foo2672 =
    let foo: Foo2672 = Foo2672.Foo Foo2671.foo

    let tryGetFoo (foo: Foo2672) : Foo2671 option =
        match foo with
        | Foo2672.Foo foo -> Some foo
        | Foo2672.Bar -> None
