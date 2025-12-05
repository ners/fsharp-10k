namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7614 =
    | Foo of Foo7613
    | Bar

[<RequireQualifiedAccess>]
module Foo7614 =
    let foo: Foo7614 = Foo7614.Foo Foo7613.foo

    let tryGetFoo (foo: Foo7614) : Foo7613 option =
        match foo with
        | Foo7614.Foo foo -> Some foo
        | Foo7614.Bar -> None
