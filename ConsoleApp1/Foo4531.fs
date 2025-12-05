namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4531 =
    | Foo of Foo4530
    | Bar

[<RequireQualifiedAccess>]
module Foo4531 =
    let foo: Foo4531 = Foo4531.Foo Foo4530.foo

    let tryGetFoo (foo: Foo4531) : Foo4530 option =
        match foo with
        | Foo4531.Foo foo -> Some foo
        | Foo4531.Bar -> None
