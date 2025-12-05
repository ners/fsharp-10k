namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5248 =
    | Foo of Foo5247
    | Bar

[<RequireQualifiedAccess>]
module Foo5248 =
    let foo: Foo5248 = Foo5248.Foo Foo5247.foo

    let tryGetFoo (foo: Foo5248) : Foo5247 option =
        match foo with
        | Foo5248.Foo foo -> Some foo
        | Foo5248.Bar -> None
