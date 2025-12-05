namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7245 =
    | Foo of Foo7244
    | Bar

[<RequireQualifiedAccess>]
module Foo7245 =
    let foo: Foo7245 = Foo7245.Foo Foo7244.foo

    let tryGetFoo (foo: Foo7245) : Foo7244 option =
        match foo with
        | Foo7245.Foo foo -> Some foo
        | Foo7245.Bar -> None
