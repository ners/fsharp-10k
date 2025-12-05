namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4388 =
    | Foo of Foo4387
    | Bar

[<RequireQualifiedAccess>]
module Foo4388 =
    let foo: Foo4388 = Foo4388.Foo Foo4387.foo

    let tryGetFoo (foo: Foo4388) : Foo4387 option =
        match foo with
        | Foo4388.Foo foo -> Some foo
        | Foo4388.Bar -> None
