namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4395 =
    | Foo of Foo4394
    | Bar

[<RequireQualifiedAccess>]
module Foo4395 =
    let foo: Foo4395 = Foo4395.Foo Foo4394.foo

    let tryGetFoo (foo: Foo4395) : Foo4394 option =
        match foo with
        | Foo4395.Foo foo -> Some foo
        | Foo4395.Bar -> None
