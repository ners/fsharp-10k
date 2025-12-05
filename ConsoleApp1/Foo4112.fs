namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4112 =
    | Foo of Foo4111
    | Bar

[<RequireQualifiedAccess>]
module Foo4112 =
    let foo: Foo4112 = Foo4112.Foo Foo4111.foo

    let tryGetFoo (foo: Foo4112) : Foo4111 option =
        match foo with
        | Foo4112.Foo foo -> Some foo
        | Foo4112.Bar -> None
