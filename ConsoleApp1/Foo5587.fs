namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5587 =
    | Foo of Foo5586
    | Bar

[<RequireQualifiedAccess>]
module Foo5587 =
    let foo: Foo5587 = Foo5587.Foo Foo5586.foo

    let tryGetFoo (foo: Foo5587) : Foo5586 option =
        match foo with
        | Foo5587.Foo foo -> Some foo
        | Foo5587.Bar -> None
