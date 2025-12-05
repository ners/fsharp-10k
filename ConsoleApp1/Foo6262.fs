namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6262 =
    | Foo of Foo6261
    | Bar

[<RequireQualifiedAccess>]
module Foo6262 =
    let foo: Foo6262 = Foo6262.Foo Foo6261.foo

    let tryGetFoo (foo: Foo6262) : Foo6261 option =
        match foo with
        | Foo6262.Foo foo -> Some foo
        | Foo6262.Bar -> None
