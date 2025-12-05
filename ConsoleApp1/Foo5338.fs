namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5338 =
    | Foo of Foo5337
    | Bar

[<RequireQualifiedAccess>]
module Foo5338 =
    let foo: Foo5338 = Foo5338.Foo Foo5337.foo

    let tryGetFoo (foo: Foo5338) : Foo5337 option =
        match foo with
        | Foo5338.Foo foo -> Some foo
        | Foo5338.Bar -> None
