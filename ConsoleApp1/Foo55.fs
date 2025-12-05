namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo55 =
    | Foo of Foo54
    | Bar

[<RequireQualifiedAccess>]
module Foo55 =
    let foo: Foo55 = Foo55.Foo Foo54.foo

    let tryGetFoo (foo: Foo55) : Foo54 option =
        match foo with
        | Foo55.Foo foo -> Some foo
        | Foo55.Bar -> None
