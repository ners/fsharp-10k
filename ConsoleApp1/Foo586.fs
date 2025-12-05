namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo586 =
    | Foo of Foo585
    | Bar

[<RequireQualifiedAccess>]
module Foo586 =
    let foo: Foo586 = Foo586.Foo Foo585.foo

    let tryGetFoo (foo: Foo586) : Foo585 option =
        match foo with
        | Foo586.Foo foo -> Some foo
        | Foo586.Bar -> None
