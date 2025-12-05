namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4440 =
    | Foo of Foo4439
    | Bar

[<RequireQualifiedAccess>]
module Foo4440 =
    let foo: Foo4440 = Foo4440.Foo Foo4439.foo

    let tryGetFoo (foo: Foo4440) : Foo4439 option =
        match foo with
        | Foo4440.Foo foo -> Some foo
        | Foo4440.Bar -> None
