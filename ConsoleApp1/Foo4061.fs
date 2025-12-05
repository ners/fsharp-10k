namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4061 =
    | Foo of Foo4060
    | Bar

[<RequireQualifiedAccess>]
module Foo4061 =
    let foo: Foo4061 = Foo4061.Foo Foo4060.foo

    let tryGetFoo (foo: Foo4061) : Foo4060 option =
        match foo with
        | Foo4061.Foo foo -> Some foo
        | Foo4061.Bar -> None
