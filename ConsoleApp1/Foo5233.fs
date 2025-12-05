namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5233 =
    | Foo of Foo5232
    | Bar

[<RequireQualifiedAccess>]
module Foo5233 =
    let foo: Foo5233 = Foo5233.Foo Foo5232.foo

    let tryGetFoo (foo: Foo5233) : Foo5232 option =
        match foo with
        | Foo5233.Foo foo -> Some foo
        | Foo5233.Bar -> None
