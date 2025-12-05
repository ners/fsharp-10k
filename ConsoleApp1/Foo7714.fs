namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7714 =
    | Foo of Foo7713
    | Bar

[<RequireQualifiedAccess>]
module Foo7714 =
    let foo: Foo7714 = Foo7714.Foo Foo7713.foo

    let tryGetFoo (foo: Foo7714) : Foo7713 option =
        match foo with
        | Foo7714.Foo foo -> Some foo
        | Foo7714.Bar -> None
