namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7016 =
    | Foo of Foo7015
    | Bar

[<RequireQualifiedAccess>]
module Foo7016 =
    let foo: Foo7016 = Foo7016.Foo Foo7015.foo

    let tryGetFoo (foo: Foo7016) : Foo7015 option =
        match foo with
        | Foo7016.Foo foo -> Some foo
        | Foo7016.Bar -> None
