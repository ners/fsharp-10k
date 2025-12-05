namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo565 =
    | Foo of Foo564
    | Bar

[<RequireQualifiedAccess>]
module Foo565 =
    let foo: Foo565 = Foo565.Foo Foo564.foo

    let tryGetFoo (foo: Foo565) : Foo564 option =
        match foo with
        | Foo565.Foo foo -> Some foo
        | Foo565.Bar -> None
