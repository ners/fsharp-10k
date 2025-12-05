namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7392 =
    | Foo of Foo7391
    | Bar

[<RequireQualifiedAccess>]
module Foo7392 =
    let foo: Foo7392 = Foo7392.Foo Foo7391.foo

    let tryGetFoo (foo: Foo7392) : Foo7391 option =
        match foo with
        | Foo7392.Foo foo -> Some foo
        | Foo7392.Bar -> None
