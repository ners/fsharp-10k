namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4614 =
    | Foo of Foo4613
    | Bar

[<RequireQualifiedAccess>]
module Foo4614 =
    let foo: Foo4614 = Foo4614.Foo Foo4613.foo

    let tryGetFoo (foo: Foo4614) : Foo4613 option =
        match foo with
        | Foo4614.Foo foo -> Some foo
        | Foo4614.Bar -> None
