namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6002 =
    | Foo of Foo6001
    | Bar

[<RequireQualifiedAccess>]
module Foo6002 =
    let foo: Foo6002 = Foo6002.Foo Foo6001.foo

    let tryGetFoo (foo: Foo6002) : Foo6001 option =
        match foo with
        | Foo6002.Foo foo -> Some foo
        | Foo6002.Bar -> None
