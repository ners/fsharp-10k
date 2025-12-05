namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6071 =
    | Foo of Foo6070
    | Bar

[<RequireQualifiedAccess>]
module Foo6071 =
    let foo: Foo6071 = Foo6071.Foo Foo6070.foo

    let tryGetFoo (foo: Foo6071) : Foo6070 option =
        match foo with
        | Foo6071.Foo foo -> Some foo
        | Foo6071.Bar -> None
