namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6207 =
    | Foo of Foo6206
    | Bar

[<RequireQualifiedAccess>]
module Foo6207 =
    let foo: Foo6207 = Foo6207.Foo Foo6206.foo

    let tryGetFoo (foo: Foo6207) : Foo6206 option =
        match foo with
        | Foo6207.Foo foo -> Some foo
        | Foo6207.Bar -> None
