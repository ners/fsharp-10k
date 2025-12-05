namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9118 =
    | Foo of Foo9117
    | Bar

[<RequireQualifiedAccess>]
module Foo9118 =
    let foo: Foo9118 = Foo9118.Foo Foo9117.foo

    let tryGetFoo (foo: Foo9118) : Foo9117 option =
        match foo with
        | Foo9118.Foo foo -> Some foo
        | Foo9118.Bar -> None
