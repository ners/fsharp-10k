namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7237 =
    | Foo of Foo7236
    | Bar

[<RequireQualifiedAccess>]
module Foo7237 =
    let foo: Foo7237 = Foo7237.Foo Foo7236.foo

    let tryGetFoo (foo: Foo7237) : Foo7236 option =
        match foo with
        | Foo7237.Foo foo -> Some foo
        | Foo7237.Bar -> None
