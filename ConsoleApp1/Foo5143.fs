namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5143 =
    | Foo of Foo5142
    | Bar

[<RequireQualifiedAccess>]
module Foo5143 =
    let foo: Foo5143 = Foo5143.Foo Foo5142.foo

    let tryGetFoo (foo: Foo5143) : Foo5142 option =
        match foo with
        | Foo5143.Foo foo -> Some foo
        | Foo5143.Bar -> None
