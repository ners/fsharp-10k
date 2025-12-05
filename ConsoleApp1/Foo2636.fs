namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2636 =
    | Foo of Foo2635
    | Bar

[<RequireQualifiedAccess>]
module Foo2636 =
    let foo: Foo2636 = Foo2636.Foo Foo2635.foo

    let tryGetFoo (foo: Foo2636) : Foo2635 option =
        match foo with
        | Foo2636.Foo foo -> Some foo
        | Foo2636.Bar -> None
