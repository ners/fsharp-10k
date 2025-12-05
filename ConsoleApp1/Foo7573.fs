namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7573 =
    | Foo of Foo7572
    | Bar

[<RequireQualifiedAccess>]
module Foo7573 =
    let foo: Foo7573 = Foo7573.Foo Foo7572.foo

    let tryGetFoo (foo: Foo7573) : Foo7572 option =
        match foo with
        | Foo7573.Foo foo -> Some foo
        | Foo7573.Bar -> None
