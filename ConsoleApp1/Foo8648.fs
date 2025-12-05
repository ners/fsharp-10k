namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8648 =
    | Foo of Foo8647
    | Bar

[<RequireQualifiedAccess>]
module Foo8648 =
    let foo: Foo8648 = Foo8648.Foo Foo8647.foo

    let tryGetFoo (foo: Foo8648) : Foo8647 option =
        match foo with
        | Foo8648.Foo foo -> Some foo
        | Foo8648.Bar -> None
