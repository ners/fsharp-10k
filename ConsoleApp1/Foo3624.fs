namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3624 =
    | Foo of Foo3623
    | Bar

[<RequireQualifiedAccess>]
module Foo3624 =
    let foo: Foo3624 = Foo3624.Foo Foo3623.foo

    let tryGetFoo (foo: Foo3624) : Foo3623 option =
        match foo with
        | Foo3624.Foo foo -> Some foo
        | Foo3624.Bar -> None
