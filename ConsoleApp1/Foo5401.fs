namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5401 =
    | Foo of Foo5400
    | Bar

[<RequireQualifiedAccess>]
module Foo5401 =
    let foo: Foo5401 = Foo5401.Foo Foo5400.foo

    let tryGetFoo (foo: Foo5401) : Foo5400 option =
        match foo with
        | Foo5401.Foo foo -> Some foo
        | Foo5401.Bar -> None
