namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7715 =
    | Foo of Foo7714
    | Bar

[<RequireQualifiedAccess>]
module Foo7715 =
    let foo: Foo7715 = Foo7715.Foo Foo7714.foo

    let tryGetFoo (foo: Foo7715) : Foo7714 option =
        match foo with
        | Foo7715.Foo foo -> Some foo
        | Foo7715.Bar -> None
