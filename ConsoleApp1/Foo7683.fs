namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7683 =
    | Foo of Foo7682
    | Bar

[<RequireQualifiedAccess>]
module Foo7683 =
    let foo: Foo7683 = Foo7683.Foo Foo7682.foo

    let tryGetFoo (foo: Foo7683) : Foo7682 option =
        match foo with
        | Foo7683.Foo foo -> Some foo
        | Foo7683.Bar -> None
