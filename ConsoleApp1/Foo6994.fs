namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6994 =
    | Foo of Foo6993
    | Bar

[<RequireQualifiedAccess>]
module Foo6994 =
    let foo: Foo6994 = Foo6994.Foo Foo6993.foo

    let tryGetFoo (foo: Foo6994) : Foo6993 option =
        match foo with
        | Foo6994.Foo foo -> Some foo
        | Foo6994.Bar -> None
