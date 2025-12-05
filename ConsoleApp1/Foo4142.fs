namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4142 =
    | Foo of Foo4141
    | Bar

[<RequireQualifiedAccess>]
module Foo4142 =
    let foo: Foo4142 = Foo4142.Foo Foo4141.foo

    let tryGetFoo (foo: Foo4142) : Foo4141 option =
        match foo with
        | Foo4142.Foo foo -> Some foo
        | Foo4142.Bar -> None
