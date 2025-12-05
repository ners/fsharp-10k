namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7717 =
    | Foo of Foo7716
    | Bar

[<RequireQualifiedAccess>]
module Foo7717 =
    let foo: Foo7717 = Foo7717.Foo Foo7716.foo

    let tryGetFoo (foo: Foo7717) : Foo7716 option =
        match foo with
        | Foo7717.Foo foo -> Some foo
        | Foo7717.Bar -> None
