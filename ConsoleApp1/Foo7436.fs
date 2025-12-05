namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7436 =
    | Foo of Foo7435
    | Bar

[<RequireQualifiedAccess>]
module Foo7436 =
    let foo: Foo7436 = Foo7436.Foo Foo7435.foo

    let tryGetFoo (foo: Foo7436) : Foo7435 option =
        match foo with
        | Foo7436.Foo foo -> Some foo
        | Foo7436.Bar -> None
