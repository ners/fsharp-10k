namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4141 =
    | Foo of Foo4140
    | Bar

[<RequireQualifiedAccess>]
module Foo4141 =
    let foo: Foo4141 = Foo4141.Foo Foo4140.foo

    let tryGetFoo (foo: Foo4141) : Foo4140 option =
        match foo with
        | Foo4141.Foo foo -> Some foo
        | Foo4141.Bar -> None
