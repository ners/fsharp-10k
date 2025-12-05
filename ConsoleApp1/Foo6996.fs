namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6996 =
    | Foo of Foo6995
    | Bar

[<RequireQualifiedAccess>]
module Foo6996 =
    let foo: Foo6996 = Foo6996.Foo Foo6995.foo

    let tryGetFoo (foo: Foo6996) : Foo6995 option =
        match foo with
        | Foo6996.Foo foo -> Some foo
        | Foo6996.Bar -> None
