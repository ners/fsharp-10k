namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4314 =
    | Foo of Foo4313
    | Bar

[<RequireQualifiedAccess>]
module Foo4314 =
    let foo: Foo4314 = Foo4314.Foo Foo4313.foo

    let tryGetFoo (foo: Foo4314) : Foo4313 option =
        match foo with
        | Foo4314.Foo foo -> Some foo
        | Foo4314.Bar -> None
