namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7390 =
    | Foo of Foo7389
    | Bar

[<RequireQualifiedAccess>]
module Foo7390 =
    let foo: Foo7390 = Foo7390.Foo Foo7389.foo

    let tryGetFoo (foo: Foo7390) : Foo7389 option =
        match foo with
        | Foo7390.Foo foo -> Some foo
        | Foo7390.Bar -> None
