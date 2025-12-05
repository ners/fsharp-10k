namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5319 =
    | Foo of Foo5318
    | Bar

[<RequireQualifiedAccess>]
module Foo5319 =
    let foo: Foo5319 = Foo5319.Foo Foo5318.foo

    let tryGetFoo (foo: Foo5319) : Foo5318 option =
        match foo with
        | Foo5319.Foo foo -> Some foo
        | Foo5319.Bar -> None
