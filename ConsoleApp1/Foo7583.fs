namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7583 =
    | Foo of Foo7582
    | Bar

[<RequireQualifiedAccess>]
module Foo7583 =
    let foo: Foo7583 = Foo7583.Foo Foo7582.foo

    let tryGetFoo (foo: Foo7583) : Foo7582 option =
        match foo with
        | Foo7583.Foo foo -> Some foo
        | Foo7583.Bar -> None
