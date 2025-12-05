namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4491 =
    | Foo of Foo4490
    | Bar

[<RequireQualifiedAccess>]
module Foo4491 =
    let foo: Foo4491 = Foo4491.Foo Foo4490.foo

    let tryGetFoo (foo: Foo4491) : Foo4490 option =
        match foo with
        | Foo4491.Foo foo -> Some foo
        | Foo4491.Bar -> None
