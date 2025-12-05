namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6709 =
    | Foo of Foo6708
    | Bar

[<RequireQualifiedAccess>]
module Foo6709 =
    let foo: Foo6709 = Foo6709.Foo Foo6708.foo

    let tryGetFoo (foo: Foo6709) : Foo6708 option =
        match foo with
        | Foo6709.Foo foo -> Some foo
        | Foo6709.Bar -> None
