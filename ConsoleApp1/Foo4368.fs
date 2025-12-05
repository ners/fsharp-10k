namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4368 =
    | Foo of Foo4367
    | Bar

[<RequireQualifiedAccess>]
module Foo4368 =
    let foo: Foo4368 = Foo4368.Foo Foo4367.foo

    let tryGetFoo (foo: Foo4368) : Foo4367 option =
        match foo with
        | Foo4368.Foo foo -> Some foo
        | Foo4368.Bar -> None
