namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4461 =
    | Foo of Foo4460
    | Bar

[<RequireQualifiedAccess>]
module Foo4461 =
    let foo: Foo4461 = Foo4461.Foo Foo4460.foo

    let tryGetFoo (foo: Foo4461) : Foo4460 option =
        match foo with
        | Foo4461.Foo foo -> Some foo
        | Foo4461.Bar -> None
