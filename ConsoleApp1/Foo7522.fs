namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7522 =
    | Foo of Foo7521
    | Bar

[<RequireQualifiedAccess>]
module Foo7522 =
    let foo: Foo7522 = Foo7522.Foo Foo7521.foo

    let tryGetFoo (foo: Foo7522) : Foo7521 option =
        match foo with
        | Foo7522.Foo foo -> Some foo
        | Foo7522.Bar -> None
