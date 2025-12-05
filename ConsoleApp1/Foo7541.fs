namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7541 =
    | Foo of Foo7540
    | Bar

[<RequireQualifiedAccess>]
module Foo7541 =
    let foo: Foo7541 = Foo7541.Foo Foo7540.foo

    let tryGetFoo (foo: Foo7541) : Foo7540 option =
        match foo with
        | Foo7541.Foo foo -> Some foo
        | Foo7541.Bar -> None
