namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6548 =
    | Foo of Foo6547
    | Bar

[<RequireQualifiedAccess>]
module Foo6548 =
    let foo: Foo6548 = Foo6548.Foo Foo6547.foo

    let tryGetFoo (foo: Foo6548) : Foo6547 option =
        match foo with
        | Foo6548.Foo foo -> Some foo
        | Foo6548.Bar -> None
