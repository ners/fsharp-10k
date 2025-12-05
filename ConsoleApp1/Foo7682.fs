namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7682 =
    | Foo of Foo7681
    | Bar

[<RequireQualifiedAccess>]
module Foo7682 =
    let foo: Foo7682 = Foo7682.Foo Foo7681.foo

    let tryGetFoo (foo: Foo7682) : Foo7681 option =
        match foo with
        | Foo7682.Foo foo -> Some foo
        | Foo7682.Bar -> None
