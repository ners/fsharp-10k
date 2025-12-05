namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5950 =
    | Foo of Foo5949
    | Bar

[<RequireQualifiedAccess>]
module Foo5950 =
    let foo: Foo5950 = Foo5950.Foo Foo5949.foo

    let tryGetFoo (foo: Foo5950) : Foo5949 option =
        match foo with
        | Foo5950.Foo foo -> Some foo
        | Foo5950.Bar -> None
