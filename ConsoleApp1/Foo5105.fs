namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5105 =
    | Foo of Foo5104
    | Bar

[<RequireQualifiedAccess>]
module Foo5105 =
    let foo: Foo5105 = Foo5105.Foo Foo5104.foo

    let tryGetFoo (foo: Foo5105) : Foo5104 option =
        match foo with
        | Foo5105.Foo foo -> Some foo
        | Foo5105.Bar -> None
