namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7443 =
    | Foo of Foo7442
    | Bar

[<RequireQualifiedAccess>]
module Foo7443 =
    let foo: Foo7443 = Foo7443.Foo Foo7442.foo

    let tryGetFoo (foo: Foo7443) : Foo7442 option =
        match foo with
        | Foo7443.Foo foo -> Some foo
        | Foo7443.Bar -> None
