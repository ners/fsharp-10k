namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4082 =
    | Foo of Foo4081
    | Bar

[<RequireQualifiedAccess>]
module Foo4082 =
    let foo: Foo4082 = Foo4082.Foo Foo4081.foo

    let tryGetFoo (foo: Foo4082) : Foo4081 option =
        match foo with
        | Foo4082.Foo foo -> Some foo
        | Foo4082.Bar -> None
