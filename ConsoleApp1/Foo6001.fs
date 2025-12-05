namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6001 =
    | Foo of Foo6000
    | Bar

[<RequireQualifiedAccess>]
module Foo6001 =
    let foo: Foo6001 = Foo6001.Foo Foo6000.foo

    let tryGetFoo (foo: Foo6001) : Foo6000 option =
        match foo with
        | Foo6001.Foo foo -> Some foo
        | Foo6001.Bar -> None
