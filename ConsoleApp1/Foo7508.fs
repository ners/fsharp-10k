namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7508 =
    | Foo of Foo7507
    | Bar

[<RequireQualifiedAccess>]
module Foo7508 =
    let foo: Foo7508 = Foo7508.Foo Foo7507.foo

    let tryGetFoo (foo: Foo7508) : Foo7507 option =
        match foo with
        | Foo7508.Foo foo -> Some foo
        | Foo7508.Bar -> None
