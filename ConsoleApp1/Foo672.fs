namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo672 =
    | Foo of Foo671
    | Bar

[<RequireQualifiedAccess>]
module Foo672 =
    let foo: Foo672 = Foo672.Foo Foo671.foo

    let tryGetFoo (foo: Foo672) : Foo671 option =
        match foo with
        | Foo672.Foo foo -> Some foo
        | Foo672.Bar -> None
