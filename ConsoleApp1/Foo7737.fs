namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7737 =
    | Foo of Foo7736
    | Bar

[<RequireQualifiedAccess>]
module Foo7737 =
    let foo: Foo7737 = Foo7737.Foo Foo7736.foo

    let tryGetFoo (foo: Foo7737) : Foo7736 option =
        match foo with
        | Foo7737.Foo foo -> Some foo
        | Foo7737.Bar -> None
