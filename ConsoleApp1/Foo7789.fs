namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7789 =
    | Foo of Foo7788
    | Bar

[<RequireQualifiedAccess>]
module Foo7789 =
    let foo: Foo7789 = Foo7789.Foo Foo7788.foo

    let tryGetFoo (foo: Foo7789) : Foo7788 option =
        match foo with
        | Foo7789.Foo foo -> Some foo
        | Foo7789.Bar -> None
