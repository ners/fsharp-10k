namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6870 =
    | Foo of Foo6869
    | Bar

[<RequireQualifiedAccess>]
module Foo6870 =
    let foo: Foo6870 = Foo6870.Foo Foo6869.foo

    let tryGetFoo (foo: Foo6870) : Foo6869 option =
        match foo with
        | Foo6870.Foo foo -> Some foo
        | Foo6870.Bar -> None
