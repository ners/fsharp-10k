namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7059 =
    | Foo of Foo7058
    | Bar

[<RequireQualifiedAccess>]
module Foo7059 =
    let foo: Foo7059 = Foo7059.Foo Foo7058.foo

    let tryGetFoo (foo: Foo7059) : Foo7058 option =
        match foo with
        | Foo7059.Foo foo -> Some foo
        | Foo7059.Bar -> None
