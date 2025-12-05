namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7567 =
    | Foo of Foo7566
    | Bar

[<RequireQualifiedAccess>]
module Foo7567 =
    let foo: Foo7567 = Foo7567.Foo Foo7566.foo

    let tryGetFoo (foo: Foo7567) : Foo7566 option =
        match foo with
        | Foo7567.Foo foo -> Some foo
        | Foo7567.Bar -> None
