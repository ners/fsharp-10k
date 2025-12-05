namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7270 =
    | Foo of Foo7269
    | Bar

[<RequireQualifiedAccess>]
module Foo7270 =
    let foo: Foo7270 = Foo7270.Foo Foo7269.foo

    let tryGetFoo (foo: Foo7270) : Foo7269 option =
        match foo with
        | Foo7270.Foo foo -> Some foo
        | Foo7270.Bar -> None
