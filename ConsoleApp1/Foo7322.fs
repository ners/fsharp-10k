namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7322 =
    | Foo of Foo7321
    | Bar

[<RequireQualifiedAccess>]
module Foo7322 =
    let foo: Foo7322 = Foo7322.Foo Foo7321.foo

    let tryGetFoo (foo: Foo7322) : Foo7321 option =
        match foo with
        | Foo7322.Foo foo -> Some foo
        | Foo7322.Bar -> None
