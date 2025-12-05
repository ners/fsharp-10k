namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6698 =
    | Foo of Foo6697
    | Bar

[<RequireQualifiedAccess>]
module Foo6698 =
    let foo: Foo6698 = Foo6698.Foo Foo6697.foo

    let tryGetFoo (foo: Foo6698) : Foo6697 option =
        match foo with
        | Foo6698.Foo foo -> Some foo
        | Foo6698.Bar -> None
