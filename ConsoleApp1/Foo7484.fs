namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7484 =
    | Foo of Foo7483
    | Bar

[<RequireQualifiedAccess>]
module Foo7484 =
    let foo: Foo7484 = Foo7484.Foo Foo7483.foo

    let tryGetFoo (foo: Foo7484) : Foo7483 option =
        match foo with
        | Foo7484.Foo foo -> Some foo
        | Foo7484.Bar -> None
