namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7520 =
    | Foo of Foo7519
    | Bar

[<RequireQualifiedAccess>]
module Foo7520 =
    let foo: Foo7520 = Foo7520.Foo Foo7519.foo

    let tryGetFoo (foo: Foo7520) : Foo7519 option =
        match foo with
        | Foo7520.Foo foo -> Some foo
        | Foo7520.Bar -> None
