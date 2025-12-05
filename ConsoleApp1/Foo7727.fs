namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7727 =
    | Foo of Foo7726
    | Bar

[<RequireQualifiedAccess>]
module Foo7727 =
    let foo: Foo7727 = Foo7727.Foo Foo7726.foo

    let tryGetFoo (foo: Foo7727) : Foo7726 option =
        match foo with
        | Foo7727.Foo foo -> Some foo
        | Foo7727.Bar -> None
