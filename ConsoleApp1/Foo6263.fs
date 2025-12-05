namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6263 =
    | Foo of Foo6262
    | Bar

[<RequireQualifiedAccess>]
module Foo6263 =
    let foo: Foo6263 = Foo6263.Foo Foo6262.foo

    let tryGetFoo (foo: Foo6263) : Foo6262 option =
        match foo with
        | Foo6263.Foo foo -> Some foo
        | Foo6263.Bar -> None
