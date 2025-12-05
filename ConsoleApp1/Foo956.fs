namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo956 =
    | Foo of Foo955
    | Bar

[<RequireQualifiedAccess>]
module Foo956 =
    let foo: Foo956 = Foo956.Foo Foo955.foo

    let tryGetFoo (foo: Foo956) : Foo955 option =
        match foo with
        | Foo956.Foo foo -> Some foo
        | Foo956.Bar -> None
