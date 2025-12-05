namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7519 =
    | Foo of Foo7518
    | Bar

[<RequireQualifiedAccess>]
module Foo7519 =
    let foo: Foo7519 = Foo7519.Foo Foo7518.foo

    let tryGetFoo (foo: Foo7519) : Foo7518 option =
        match foo with
        | Foo7519.Foo foo -> Some foo
        | Foo7519.Bar -> None
