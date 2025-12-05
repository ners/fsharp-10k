namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo280 =
    | Foo of Foo279
    | Bar

[<RequireQualifiedAccess>]
module Foo280 =
    let foo: Foo280 = Foo280.Foo Foo279.foo

    let tryGetFoo (foo: Foo280) : Foo279 option =
        match foo with
        | Foo280.Foo foo -> Some foo
        | Foo280.Bar -> None
