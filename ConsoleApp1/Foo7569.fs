namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7569 =
    | Foo of Foo7568
    | Bar

[<RequireQualifiedAccess>]
module Foo7569 =
    let foo: Foo7569 = Foo7569.Foo Foo7568.foo

    let tryGetFoo (foo: Foo7569) : Foo7568 option =
        match foo with
        | Foo7569.Foo foo -> Some foo
        | Foo7569.Bar -> None
