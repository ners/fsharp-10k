namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6003 =
    | Foo of Foo6002
    | Bar

[<RequireQualifiedAccess>]
module Foo6003 =
    let foo: Foo6003 = Foo6003.Foo Foo6002.foo

    let tryGetFoo (foo: Foo6003) : Foo6002 option =
        match foo with
        | Foo6003.Foo foo -> Some foo
        | Foo6003.Bar -> None
