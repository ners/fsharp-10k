namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7418 =
    | Foo of Foo7417
    | Bar

[<RequireQualifiedAccess>]
module Foo7418 =
    let foo: Foo7418 = Foo7418.Foo Foo7417.foo

    let tryGetFoo (foo: Foo7418) : Foo7417 option =
        match foo with
        | Foo7418.Foo foo -> Some foo
        | Foo7418.Bar -> None
