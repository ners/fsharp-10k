namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6905 =
    | Foo of Foo6904
    | Bar

[<RequireQualifiedAccess>]
module Foo6905 =
    let foo: Foo6905 = Foo6905.Foo Foo6904.foo

    let tryGetFoo (foo: Foo6905) : Foo6904 option =
        match foo with
        | Foo6905.Foo foo -> Some foo
        | Foo6905.Bar -> None
