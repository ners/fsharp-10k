namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6769 =
    | Foo of Foo6768
    | Bar

[<RequireQualifiedAccess>]
module Foo6769 =
    let foo: Foo6769 = Foo6769.Foo Foo6768.foo

    let tryGetFoo (foo: Foo6769) : Foo6768 option =
        match foo with
        | Foo6769.Foo foo -> Some foo
        | Foo6769.Bar -> None
