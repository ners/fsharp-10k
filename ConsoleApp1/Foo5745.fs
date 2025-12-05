namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5745 =
    | Foo of Foo5744
    | Bar

[<RequireQualifiedAccess>]
module Foo5745 =
    let foo: Foo5745 = Foo5745.Foo Foo5744.foo

    let tryGetFoo (foo: Foo5745) : Foo5744 option =
        match foo with
        | Foo5745.Foo foo -> Some foo
        | Foo5745.Bar -> None
