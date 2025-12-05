namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6699 =
    | Foo of Foo6698
    | Bar

[<RequireQualifiedAccess>]
module Foo6699 =
    let foo: Foo6699 = Foo6699.Foo Foo6698.foo

    let tryGetFoo (foo: Foo6699) : Foo6698 option =
        match foo with
        | Foo6699.Foo foo -> Some foo
        | Foo6699.Bar -> None
