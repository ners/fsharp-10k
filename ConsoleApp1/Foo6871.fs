namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6871 =
    | Foo of Foo6870
    | Bar

[<RequireQualifiedAccess>]
module Foo6871 =
    let foo: Foo6871 = Foo6871.Foo Foo6870.foo

    let tryGetFoo (foo: Foo6871) : Foo6870 option =
        match foo with
        | Foo6871.Foo foo -> Some foo
        | Foo6871.Bar -> None
