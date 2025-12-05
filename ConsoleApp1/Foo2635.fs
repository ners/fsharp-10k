namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2635 =
    | Foo of Foo2634
    | Bar

[<RequireQualifiedAccess>]
module Foo2635 =
    let foo: Foo2635 = Foo2635.Foo Foo2634.foo

    let tryGetFoo (foo: Foo2635) : Foo2634 option =
        match foo with
        | Foo2635.Foo foo -> Some foo
        | Foo2635.Bar -> None
