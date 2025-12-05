namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6504 =
    | Foo of Foo6503
    | Bar

[<RequireQualifiedAccess>]
module Foo6504 =
    let foo: Foo6504 = Foo6504.Foo Foo6503.foo

    let tryGetFoo (foo: Foo6504) : Foo6503 option =
        match foo with
        | Foo6504.Foo foo -> Some foo
        | Foo6504.Bar -> None
