namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5306 =
    | Foo of Foo5305
    | Bar

[<RequireQualifiedAccess>]
module Foo5306 =
    let foo: Foo5306 = Foo5306.Foo Foo5305.foo

    let tryGetFoo (foo: Foo5306) : Foo5305 option =
        match foo with
        | Foo5306.Foo foo -> Some foo
        | Foo5306.Bar -> None
