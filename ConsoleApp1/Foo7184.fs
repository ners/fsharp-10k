namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7184 =
    | Foo of Foo7183
    | Bar

[<RequireQualifiedAccess>]
module Foo7184 =
    let foo: Foo7184 = Foo7184.Foo Foo7183.foo

    let tryGetFoo (foo: Foo7184) : Foo7183 option =
        match foo with
        | Foo7184.Foo foo -> Some foo
        | Foo7184.Bar -> None
