namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9636 =
    | Foo of Foo9635
    | Bar

[<RequireQualifiedAccess>]
module Foo9636 =
    let foo: Foo9636 = Foo9636.Foo Foo9635.foo

    let tryGetFoo (foo: Foo9636) : Foo9635 option =
        match foo with
        | Foo9636.Foo foo -> Some foo
        | Foo9636.Bar -> None
