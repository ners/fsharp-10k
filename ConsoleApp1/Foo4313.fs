namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4313 =
    | Foo of Foo4312
    | Bar

[<RequireQualifiedAccess>]
module Foo4313 =
    let foo: Foo4313 = Foo4313.Foo Foo4312.foo

    let tryGetFoo (foo: Foo4313) : Foo4312 option =
        match foo with
        | Foo4313.Foo foo -> Some foo
        | Foo4313.Bar -> None
