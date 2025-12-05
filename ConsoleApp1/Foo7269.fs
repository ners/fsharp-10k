namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7269 =
    | Foo of Foo7268
    | Bar

[<RequireQualifiedAccess>]
module Foo7269 =
    let foo: Foo7269 = Foo7269.Foo Foo7268.foo

    let tryGetFoo (foo: Foo7269) : Foo7268 option =
        match foo with
        | Foo7269.Foo foo -> Some foo
        | Foo7269.Bar -> None
