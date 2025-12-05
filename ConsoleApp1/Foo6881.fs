namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6881 =
    | Foo of Foo6880
    | Bar

[<RequireQualifiedAccess>]
module Foo6881 =
    let foo: Foo6881 = Foo6881.Foo Foo6880.foo

    let tryGetFoo (foo: Foo6881) : Foo6880 option =
        match foo with
        | Foo6881.Foo foo -> Some foo
        | Foo6881.Bar -> None
