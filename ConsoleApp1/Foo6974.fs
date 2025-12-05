namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6974 =
    | Foo of Foo6973
    | Bar

[<RequireQualifiedAccess>]
module Foo6974 =
    let foo: Foo6974 = Foo6974.Foo Foo6973.foo

    let tryGetFoo (foo: Foo6974) : Foo6973 option =
        match foo with
        | Foo6974.Foo foo -> Some foo
        | Foo6974.Bar -> None
