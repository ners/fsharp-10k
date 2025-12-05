namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7928 =
    | Foo of Foo7927
    | Bar

[<RequireQualifiedAccess>]
module Foo7928 =
    let foo: Foo7928 = Foo7928.Foo Foo7927.foo

    let tryGetFoo (foo: Foo7928) : Foo7927 option =
        match foo with
        | Foo7928.Foo foo -> Some foo
        | Foo7928.Bar -> None
