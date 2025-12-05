namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5588 =
    | Foo of Foo5587
    | Bar

[<RequireQualifiedAccess>]
module Foo5588 =
    let foo: Foo5588 = Foo5588.Foo Foo5587.foo

    let tryGetFoo (foo: Foo5588) : Foo5587 option =
        match foo with
        | Foo5588.Foo foo -> Some foo
        | Foo5588.Bar -> None
