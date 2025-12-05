namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7596 =
    | Foo of Foo7595
    | Bar

[<RequireQualifiedAccess>]
module Foo7596 =
    let foo: Foo7596 = Foo7596.Foo Foo7595.foo

    let tryGetFoo (foo: Foo7596) : Foo7595 option =
        match foo with
        | Foo7596.Foo foo -> Some foo
        | Foo7596.Bar -> None
