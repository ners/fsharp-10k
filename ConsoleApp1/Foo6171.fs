namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6171 =
    | Foo of Foo6170
    | Bar

[<RequireQualifiedAccess>]
module Foo6171 =
    let foo: Foo6171 = Foo6171.Foo Foo6170.foo

    let tryGetFoo (foo: Foo6171) : Foo6170 option =
        match foo with
        | Foo6171.Foo foo -> Some foo
        | Foo6171.Bar -> None
