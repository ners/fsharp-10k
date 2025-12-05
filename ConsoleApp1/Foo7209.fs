namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7209 =
    | Foo of Foo7208
    | Bar

[<RequireQualifiedAccess>]
module Foo7209 =
    let foo: Foo7209 = Foo7209.Foo Foo7208.foo

    let tryGetFoo (foo: Foo7209) : Foo7208 option =
        match foo with
        | Foo7209.Foo foo -> Some foo
        | Foo7209.Bar -> None
