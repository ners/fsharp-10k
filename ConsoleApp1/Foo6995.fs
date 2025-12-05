namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6995 =
    | Foo of Foo6994
    | Bar

[<RequireQualifiedAccess>]
module Foo6995 =
    let foo: Foo6995 = Foo6995.Foo Foo6994.foo

    let tryGetFoo (foo: Foo6995) : Foo6994 option =
        match foo with
        | Foo6995.Foo foo -> Some foo
        | Foo6995.Bar -> None
