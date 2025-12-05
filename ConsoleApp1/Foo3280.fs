namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3280 =
    | Foo of Foo3279
    | Bar

[<RequireQualifiedAccess>]
module Foo3280 =
    let foo: Foo3280 = Foo3280.Foo Foo3279.foo

    let tryGetFoo (foo: Foo3280) : Foo3279 option =
        match foo with
        | Foo3280.Foo foo -> Some foo
        | Foo3280.Bar -> None
