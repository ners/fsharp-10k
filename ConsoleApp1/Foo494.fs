namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo494 =
    | Foo of Foo493
    | Bar

[<RequireQualifiedAccess>]
module Foo494 =
    let foo: Foo494 = Foo494.Foo Foo493.foo

    let tryGetFoo (foo: Foo494) : Foo493 option =
        match foo with
        | Foo494.Foo foo -> Some foo
        | Foo494.Bar -> None
