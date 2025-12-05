namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7487 =
    | Foo of Foo7486
    | Bar

[<RequireQualifiedAccess>]
module Foo7487 =
    let foo: Foo7487 = Foo7487.Foo Foo7486.foo

    let tryGetFoo (foo: Foo7487) : Foo7486 option =
        match foo with
        | Foo7487.Foo foo -> Some foo
        | Foo7487.Bar -> None
