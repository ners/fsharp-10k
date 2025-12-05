namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6586 =
    | Foo of Foo6585
    | Bar

[<RequireQualifiedAccess>]
module Foo6586 =
    let foo: Foo6586 = Foo6586.Foo Foo6585.foo

    let tryGetFoo (foo: Foo6586) : Foo6585 option =
        match foo with
        | Foo6586.Foo foo -> Some foo
        | Foo6586.Bar -> None
