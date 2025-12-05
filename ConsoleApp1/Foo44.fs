namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo44 =
    | Foo of Foo43
    | Bar

[<RequireQualifiedAccess>]
module Foo44 =
    let foo: Foo44 = Foo44.Foo Foo43.foo

    let tryGetFoo (foo: Foo44) : Foo43 option =
        match foo with
        | Foo44.Foo foo -> Some foo
        | Foo44.Bar -> None
