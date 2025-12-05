namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9119 =
    | Foo of Foo9118
    | Bar

[<RequireQualifiedAccess>]
module Foo9119 =
    let foo: Foo9119 = Foo9119.Foo Foo9118.foo

    let tryGetFoo (foo: Foo9119) : Foo9118 option =
        match foo with
        | Foo9119.Foo foo -> Some foo
        | Foo9119.Bar -> None
