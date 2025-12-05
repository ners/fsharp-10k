namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4477 =
    | Foo of Foo4476
    | Bar

[<RequireQualifiedAccess>]
module Foo4477 =
    let foo: Foo4477 = Foo4477.Foo Foo4476.foo

    let tryGetFoo (foo: Foo4477) : Foo4476 option =
        match foo with
        | Foo4477.Foo foo -> Some foo
        | Foo4477.Bar -> None
