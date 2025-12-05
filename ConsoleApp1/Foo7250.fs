namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7250 =
    | Foo of Foo7249
    | Bar

[<RequireQualifiedAccess>]
module Foo7250 =
    let foo: Foo7250 = Foo7250.Foo Foo7249.foo

    let tryGetFoo (foo: Foo7250) : Foo7249 option =
        match foo with
        | Foo7250.Foo foo -> Some foo
        | Foo7250.Bar -> None
