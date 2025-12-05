namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6293 =
    | Foo of Foo6292
    | Bar

[<RequireQualifiedAccess>]
module Foo6293 =
    let foo: Foo6293 = Foo6293.Foo Foo6292.foo

    let tryGetFoo (foo: Foo6293) : Foo6292 option =
        match foo with
        | Foo6293.Foo foo -> Some foo
        | Foo6293.Bar -> None
