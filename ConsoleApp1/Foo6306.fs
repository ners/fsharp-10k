namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6306 =
    | Foo of Foo6305
    | Bar

[<RequireQualifiedAccess>]
module Foo6306 =
    let foo: Foo6306 = Foo6306.Foo Foo6305.foo

    let tryGetFoo (foo: Foo6306) : Foo6305 option =
        match foo with
        | Foo6306.Foo foo -> Some foo
        | Foo6306.Bar -> None
