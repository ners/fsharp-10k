namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6768 =
    | Foo of Foo6767
    | Bar

[<RequireQualifiedAccess>]
module Foo6768 =
    let foo: Foo6768 = Foo6768.Foo Foo6767.foo

    let tryGetFoo (foo: Foo6768) : Foo6767 option =
        match foo with
        | Foo6768.Foo foo -> Some foo
        | Foo6768.Bar -> None
