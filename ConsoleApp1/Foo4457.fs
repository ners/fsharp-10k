namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4457 =
    | Foo of Foo4456
    | Bar

[<RequireQualifiedAccess>]
module Foo4457 =
    let foo: Foo4457 = Foo4457.Foo Foo4456.foo

    let tryGetFoo (foo: Foo4457) : Foo4456 option =
        match foo with
        | Foo4457.Foo foo -> Some foo
        | Foo4457.Bar -> None
