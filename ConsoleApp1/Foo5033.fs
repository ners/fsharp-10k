namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5033 =
    | Foo of Foo5032
    | Bar

[<RequireQualifiedAccess>]
module Foo5033 =
    let foo: Foo5033 = Foo5033.Foo Foo5032.foo

    let tryGetFoo (foo: Foo5033) : Foo5032 option =
        match foo with
        | Foo5033.Foo foo -> Some foo
        | Foo5033.Bar -> None
