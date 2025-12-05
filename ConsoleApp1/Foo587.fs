namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo587 =
    | Foo of Foo586
    | Bar

[<RequireQualifiedAccess>]
module Foo587 =
    let foo: Foo587 = Foo587.Foo Foo586.foo

    let tryGetFoo (foo: Foo587) : Foo586 option =
        match foo with
        | Foo587.Foo foo -> Some foo
        | Foo587.Bar -> None
