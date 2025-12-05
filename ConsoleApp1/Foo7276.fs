namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7276 =
    | Foo of Foo7275
    | Bar

[<RequireQualifiedAccess>]
module Foo7276 =
    let foo: Foo7276 = Foo7276.Foo Foo7275.foo

    let tryGetFoo (foo: Foo7276) : Foo7275 option =
        match foo with
        | Foo7276.Foo foo -> Some foo
        | Foo7276.Bar -> None
