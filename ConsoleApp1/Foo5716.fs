namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5716 =
    | Foo of Foo5715
    | Bar

[<RequireQualifiedAccess>]
module Foo5716 =
    let foo: Foo5716 = Foo5716.Foo Foo5715.foo

    let tryGetFoo (foo: Foo5716) : Foo5715 option =
        match foo with
        | Foo5716.Foo foo -> Some foo
        | Foo5716.Bar -> None
