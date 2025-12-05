namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7238 =
    | Foo of Foo7237
    | Bar

[<RequireQualifiedAccess>]
module Foo7238 =
    let foo: Foo7238 = Foo7238.Foo Foo7237.foo

    let tryGetFoo (foo: Foo7238) : Foo7237 option =
        match foo with
        | Foo7238.Foo foo -> Some foo
        | Foo7238.Bar -> None
