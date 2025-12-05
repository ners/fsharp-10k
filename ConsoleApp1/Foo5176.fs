namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5176 =
    | Foo of Foo5175
    | Bar

[<RequireQualifiedAccess>]
module Foo5176 =
    let foo: Foo5176 = Foo5176.Foo Foo5175.foo

    let tryGetFoo (foo: Foo5176) : Foo5175 option =
        match foo with
        | Foo5176.Foo foo -> Some foo
        | Foo5176.Bar -> None
