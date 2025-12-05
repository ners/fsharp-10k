namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2828 =
    | Foo of Foo2827
    | Bar

[<RequireQualifiedAccess>]
module Foo2828 =
    let foo: Foo2828 = Foo2828.Foo Foo2827.foo

    let tryGetFoo (foo: Foo2828) : Foo2827 option =
        match foo with
        | Foo2828.Foo foo -> Some foo
        | Foo2828.Bar -> None
