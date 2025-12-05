namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7331 =
    | Foo of Foo7330
    | Bar

[<RequireQualifiedAccess>]
module Foo7331 =
    let foo: Foo7331 = Foo7331.Foo Foo7330.foo

    let tryGetFoo (foo: Foo7331) : Foo7330 option =
        match foo with
        | Foo7331.Foo foo -> Some foo
        | Foo7331.Bar -> None
