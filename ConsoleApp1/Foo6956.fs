namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6956 =
    | Foo of Foo6955
    | Bar

[<RequireQualifiedAccess>]
module Foo6956 =
    let foo: Foo6956 = Foo6956.Foo Foo6955.foo

    let tryGetFoo (foo: Foo6956) : Foo6955 option =
        match foo with
        | Foo6956.Foo foo -> Some foo
        | Foo6956.Bar -> None
