namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7681 =
    | Foo of Foo7680
    | Bar

[<RequireQualifiedAccess>]
module Foo7681 =
    let foo: Foo7681 = Foo7681.Foo Foo7680.foo

    let tryGetFoo (foo: Foo7681) : Foo7680 option =
        match foo with
        | Foo7681.Foo foo -> Some foo
        | Foo7681.Bar -> None
