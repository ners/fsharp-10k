namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4270 =
    | Foo of Foo4269
    | Bar

[<RequireQualifiedAccess>]
module Foo4270 =
    let foo: Foo4270 = Foo4270.Foo Foo4269.foo

    let tryGetFoo (foo: Foo4270) : Foo4269 option =
        match foo with
        | Foo4270.Foo foo -> Some foo
        | Foo4270.Bar -> None
