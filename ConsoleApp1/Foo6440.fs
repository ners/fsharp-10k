namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6440 =
    | Foo of Foo6439
    | Bar

[<RequireQualifiedAccess>]
module Foo6440 =
    let foo: Foo6440 = Foo6440.Foo Foo6439.foo

    let tryGetFoo (foo: Foo6440) : Foo6439 option =
        match foo with
        | Foo6440.Foo foo -> Some foo
        | Foo6440.Bar -> None
