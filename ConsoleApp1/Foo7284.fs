namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7284 =
    | Foo of Foo7283
    | Bar

[<RequireQualifiedAccess>]
module Foo7284 =
    let foo: Foo7284 = Foo7284.Foo Foo7283.foo

    let tryGetFoo (foo: Foo7284) : Foo7283 option =
        match foo with
        | Foo7284.Foo foo -> Some foo
        | Foo7284.Bar -> None
