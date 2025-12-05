namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6229 =
    | Foo of Foo6228
    | Bar

[<RequireQualifiedAccess>]
module Foo6229 =
    let foo: Foo6229 = Foo6229.Foo Foo6228.foo

    let tryGetFoo (foo: Foo6229) : Foo6228 option =
        match foo with
        | Foo6229.Foo foo -> Some foo
        | Foo6229.Bar -> None
