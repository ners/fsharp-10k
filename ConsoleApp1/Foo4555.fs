namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4555 =
    | Foo of Foo4554
    | Bar

[<RequireQualifiedAccess>]
module Foo4555 =
    let foo: Foo4555 = Foo4555.Foo Foo4554.foo

    let tryGetFoo (foo: Foo4555) : Foo4554 option =
        match foo with
        | Foo4555.Foo foo -> Some foo
        | Foo4555.Bar -> None
