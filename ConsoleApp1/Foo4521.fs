namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4521 =
    | Foo of Foo4520
    | Bar

[<RequireQualifiedAccess>]
module Foo4521 =
    let foo: Foo4521 = Foo4521.Foo Foo4520.foo

    let tryGetFoo (foo: Foo4521) : Foo4520 option =
        match foo with
        | Foo4521.Foo foo -> Some foo
        | Foo4521.Bar -> None
