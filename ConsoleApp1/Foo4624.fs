namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4624 =
    | Foo of Foo4623
    | Bar

[<RequireQualifiedAccess>]
module Foo4624 =
    let foo: Foo4624 = Foo4624.Foo Foo4623.foo

    let tryGetFoo (foo: Foo4624) : Foo4623 option =
        match foo with
        | Foo4624.Foo foo -> Some foo
        | Foo4624.Bar -> None
