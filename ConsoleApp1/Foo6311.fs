namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6311 =
    | Foo of Foo6310
    | Bar

[<RequireQualifiedAccess>]
module Foo6311 =
    let foo: Foo6311 = Foo6311.Foo Foo6310.foo

    let tryGetFoo (foo: Foo6311) : Foo6310 option =
        match foo with
        | Foo6311.Foo foo -> Some foo
        | Foo6311.Bar -> None
