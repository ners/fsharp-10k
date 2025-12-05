namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5247 =
    | Foo of Foo5246
    | Bar

[<RequireQualifiedAccess>]
module Foo5247 =
    let foo: Foo5247 = Foo5247.Foo Foo5246.foo

    let tryGetFoo (foo: Foo5247) : Foo5246 option =
        match foo with
        | Foo5247.Foo foo -> Some foo
        | Foo5247.Bar -> None
