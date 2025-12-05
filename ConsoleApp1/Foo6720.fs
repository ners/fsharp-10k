namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6720 =
    | Foo of Foo6719
    | Bar

[<RequireQualifiedAccess>]
module Foo6720 =
    let foo: Foo6720 = Foo6720.Foo Foo6719.foo

    let tryGetFoo (foo: Foo6720) : Foo6719 option =
        match foo with
        | Foo6720.Foo foo -> Some foo
        | Foo6720.Bar -> None
