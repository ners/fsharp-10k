namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7538 =
    | Foo of Foo7537
    | Bar

[<RequireQualifiedAccess>]
module Foo7538 =
    let foo: Foo7538 = Foo7538.Foo Foo7537.foo

    let tryGetFoo (foo: Foo7538) : Foo7537 option =
        match foo with
        | Foo7538.Foo foo -> Some foo
        | Foo7538.Bar -> None
