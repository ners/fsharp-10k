namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5271 =
    | Foo of Foo5270
    | Bar

[<RequireQualifiedAccess>]
module Foo5271 =
    let foo: Foo5271 = Foo5271.Foo Foo5270.foo

    let tryGetFoo (foo: Foo5271) : Foo5270 option =
        match foo with
        | Foo5271.Foo foo -> Some foo
        | Foo5271.Bar -> None
