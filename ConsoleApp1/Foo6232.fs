namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6232 =
    | Foo of Foo6231
    | Bar

[<RequireQualifiedAccess>]
module Foo6232 =
    let foo: Foo6232 = Foo6232.Foo Foo6231.foo

    let tryGetFoo (foo: Foo6232) : Foo6231 option =
        match foo with
        | Foo6232.Foo foo -> Some foo
        | Foo6232.Bar -> None
