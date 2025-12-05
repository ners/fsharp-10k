namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5320 =
    | Foo of Foo5319
    | Bar

[<RequireQualifiedAccess>]
module Foo5320 =
    let foo: Foo5320 = Foo5320.Foo Foo5319.foo

    let tryGetFoo (foo: Foo5320) : Foo5319 option =
        match foo with
        | Foo5320.Foo foo -> Some foo
        | Foo5320.Bar -> None
