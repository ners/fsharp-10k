namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6453 =
    | Foo of Foo6452
    | Bar

[<RequireQualifiedAccess>]
module Foo6453 =
    let foo: Foo6453 = Foo6453.Foo Foo6452.foo

    let tryGetFoo (foo: Foo6453) : Foo6452 option =
        match foo with
        | Foo6453.Foo foo -> Some foo
        | Foo6453.Bar -> None
