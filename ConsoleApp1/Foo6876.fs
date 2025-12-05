namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6876 =
    | Foo of Foo6875
    | Bar

[<RequireQualifiedAccess>]
module Foo6876 =
    let foo: Foo6876 = Foo6876.Foo Foo6875.foo

    let tryGetFoo (foo: Foo6876) : Foo6875 option =
        match foo with
        | Foo6876.Foo foo -> Some foo
        | Foo6876.Bar -> None
