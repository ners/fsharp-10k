namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7058 =
    | Foo of Foo7057
    | Bar

[<RequireQualifiedAccess>]
module Foo7058 =
    let foo: Foo7058 = Foo7058.Foo Foo7057.foo

    let tryGetFoo (foo: Foo7058) : Foo7057 option =
        match foo with
        | Foo7058.Foo foo -> Some foo
        | Foo7058.Bar -> None
