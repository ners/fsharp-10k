namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7195 =
    | Foo of Foo7194
    | Bar

[<RequireQualifiedAccess>]
module Foo7195 =
    let foo: Foo7195 = Foo7195.Foo Foo7194.foo

    let tryGetFoo (foo: Foo7195) : Foo7194 option =
        match foo with
        | Foo7195.Foo foo -> Some foo
        | Foo7195.Bar -> None
