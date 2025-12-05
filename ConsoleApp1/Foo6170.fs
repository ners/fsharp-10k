namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6170 =
    | Foo of Foo6169
    | Bar

[<RequireQualifiedAccess>]
module Foo6170 =
    let foo: Foo6170 = Foo6170.Foo Foo6169.foo

    let tryGetFoo (foo: Foo6170) : Foo6169 option =
        match foo with
        | Foo6170.Foo foo -> Some foo
        | Foo6170.Bar -> None
