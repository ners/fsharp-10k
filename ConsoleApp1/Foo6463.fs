namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6463 =
    | Foo of Foo6462
    | Bar

[<RequireQualifiedAccess>]
module Foo6463 =
    let foo: Foo6463 = Foo6463.Foo Foo6462.foo

    let tryGetFoo (foo: Foo6463) : Foo6462 option =
        match foo with
        | Foo6463.Foo foo -> Some foo
        | Foo6463.Bar -> None
