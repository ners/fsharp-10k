namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6384 =
    | Foo of Foo6383
    | Bar

[<RequireQualifiedAccess>]
module Foo6384 =
    let foo: Foo6384 = Foo6384.Foo Foo6383.foo

    let tryGetFoo (foo: Foo6384) : Foo6383 option =
        match foo with
        | Foo6384.Foo foo -> Some foo
        | Foo6384.Bar -> None
