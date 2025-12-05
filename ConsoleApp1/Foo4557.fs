namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4557 =
    | Foo of Foo4556
    | Bar

[<RequireQualifiedAccess>]
module Foo4557 =
    let foo: Foo4557 = Foo4557.Foo Foo4556.foo

    let tryGetFoo (foo: Foo4557) : Foo4556 option =
        match foo with
        | Foo4557.Foo foo -> Some foo
        | Foo4557.Bar -> None
