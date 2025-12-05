namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6228 =
    | Foo of Foo6227
    | Bar

[<RequireQualifiedAccess>]
module Foo6228 =
    let foo: Foo6228 = Foo6228.Foo Foo6227.foo

    let tryGetFoo (foo: Foo6228) : Foo6227 option =
        match foo with
        | Foo6228.Foo foo -> Some foo
        | Foo6228.Bar -> None
