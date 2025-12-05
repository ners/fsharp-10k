namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3956 =
    | Foo of Foo3955
    | Bar

[<RequireQualifiedAccess>]
module Foo3956 =
    let foo: Foo3956 = Foo3956.Foo Foo3955.foo

    let tryGetFoo (foo: Foo3956) : Foo3955 option =
        match foo with
        | Foo3956.Foo foo -> Some foo
        | Foo3956.Bar -> None
