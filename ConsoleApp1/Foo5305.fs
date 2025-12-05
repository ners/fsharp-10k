namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5305 =
    | Foo of Foo5304
    | Bar

[<RequireQualifiedAccess>]
module Foo5305 =
    let foo: Foo5305 = Foo5305.Foo Foo5304.foo

    let tryGetFoo (foo: Foo5305) : Foo5304 option =
        match foo with
        | Foo5305.Foo foo -> Some foo
        | Foo5305.Bar -> None
