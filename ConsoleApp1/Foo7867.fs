namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7867 =
    | Foo of Foo7866
    | Bar

[<RequireQualifiedAccess>]
module Foo7867 =
    let foo: Foo7867 = Foo7867.Foo Foo7866.foo

    let tryGetFoo (foo: Foo7867) : Foo7866 option =
        match foo with
        | Foo7867.Foo foo -> Some foo
        | Foo7867.Bar -> None
