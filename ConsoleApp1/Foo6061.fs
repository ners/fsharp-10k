namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6061 =
    | Foo of Foo6060
    | Bar

[<RequireQualifiedAccess>]
module Foo6061 =
    let foo: Foo6061 = Foo6061.Foo Foo6060.foo

    let tryGetFoo (foo: Foo6061) : Foo6060 option =
        match foo with
        | Foo6061.Foo foo -> Some foo
        | Foo6061.Bar -> None
