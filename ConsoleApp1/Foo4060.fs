namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4060 =
    | Foo of Foo4059
    | Bar

[<RequireQualifiedAccess>]
module Foo4060 =
    let foo: Foo4060 = Foo4060.Foo Foo4059.foo

    let tryGetFoo (foo: Foo4060) : Foo4059 option =
        match foo with
        | Foo4060.Foo foo -> Some foo
        | Foo4060.Bar -> None
