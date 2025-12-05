namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4967 =
    | Foo of Foo4966
    | Bar

[<RequireQualifiedAccess>]
module Foo4967 =
    let foo: Foo4967 = Foo4967.Foo Foo4966.foo

    let tryGetFoo (foo: Foo4967) : Foo4966 option =
        match foo with
        | Foo4967.Foo foo -> Some foo
        | Foo4967.Bar -> None
