namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5956 =
    | Foo of Foo5955
    | Bar

[<RequireQualifiedAccess>]
module Foo5956 =
    let foo: Foo5956 = Foo5956.Foo Foo5955.foo

    let tryGetFoo (foo: Foo5956) : Foo5955 option =
        match foo with
        | Foo5956.Foo foo -> Some foo
        | Foo5956.Bar -> None
