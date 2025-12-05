namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4396 =
    | Foo of Foo4395
    | Bar

[<RequireQualifiedAccess>]
module Foo4396 =
    let foo: Foo4396 = Foo4396.Foo Foo4395.foo

    let tryGetFoo (foo: Foo4396) : Foo4395 option =
        match foo with
        | Foo4396.Foo foo -> Some foo
        | Foo4396.Bar -> None
