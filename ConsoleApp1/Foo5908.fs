namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5908 =
    | Foo of Foo5907
    | Bar

[<RequireQualifiedAccess>]
module Foo5908 =
    let foo: Foo5908 = Foo5908.Foo Foo5907.foo

    let tryGetFoo (foo: Foo5908) : Foo5907 option =
        match foo with
        | Foo5908.Foo foo -> Some foo
        | Foo5908.Bar -> None
