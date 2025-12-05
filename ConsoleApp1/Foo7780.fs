namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7780 =
    | Foo of Foo7779
    | Bar

[<RequireQualifiedAccess>]
module Foo7780 =
    let foo: Foo7780 = Foo7780.Foo Foo7779.foo

    let tryGetFoo (foo: Foo7780) : Foo7779 option =
        match foo with
        | Foo7780.Foo foo -> Some foo
        | Foo7780.Bar -> None
