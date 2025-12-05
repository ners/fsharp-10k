namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7278 =
    | Foo of Foo7277
    | Bar

[<RequireQualifiedAccess>]
module Foo7278 =
    let foo: Foo7278 = Foo7278.Foo Foo7277.foo

    let tryGetFoo (foo: Foo7278) : Foo7277 option =
        match foo with
        | Foo7278.Foo foo -> Some foo
        | Foo7278.Bar -> None
