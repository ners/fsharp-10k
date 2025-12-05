namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5718 =
    | Foo of Foo5717
    | Bar

[<RequireQualifiedAccess>]
module Foo5718 =
    let foo: Foo5718 = Foo5718.Foo Foo5717.foo

    let tryGetFoo (foo: Foo5718) : Foo5717 option =
        match foo with
        | Foo5718.Foo foo -> Some foo
        | Foo5718.Bar -> None
