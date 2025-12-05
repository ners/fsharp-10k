namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6705 =
    | Foo of Foo6704
    | Bar

[<RequireQualifiedAccess>]
module Foo6705 =
    let foo: Foo6705 = Foo6705.Foo Foo6704.foo

    let tryGetFoo (foo: Foo6705) : Foo6704 option =
        match foo with
        | Foo6705.Foo foo -> Some foo
        | Foo6705.Bar -> None
