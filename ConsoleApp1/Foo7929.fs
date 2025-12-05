namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7929 =
    | Foo of Foo7928
    | Bar

[<RequireQualifiedAccess>]
module Foo7929 =
    let foo: Foo7929 = Foo7929.Foo Foo7928.foo

    let tryGetFoo (foo: Foo7929) : Foo7928 option =
        match foo with
        | Foo7929.Foo foo -> Some foo
        | Foo7929.Bar -> None
