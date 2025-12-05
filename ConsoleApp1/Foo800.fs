namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo800 =
    | Foo of Foo799
    | Bar

[<RequireQualifiedAccess>]
module Foo800 =
    let foo: Foo800 = Foo800.Foo Foo799.foo

    let tryGetFoo (foo: Foo800) : Foo799 option =
        match foo with
        | Foo800.Foo foo -> Some foo
        | Foo800.Bar -> None
