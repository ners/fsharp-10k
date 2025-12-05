namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4278 =
    | Foo of Foo4277
    | Bar

[<RequireQualifiedAccess>]
module Foo4278 =
    let foo: Foo4278 = Foo4278.Foo Foo4277.foo

    let tryGetFoo (foo: Foo4278) : Foo4277 option =
        match foo with
        | Foo4278.Foo foo -> Some foo
        | Foo4278.Bar -> None
