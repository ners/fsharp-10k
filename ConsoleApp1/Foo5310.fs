namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5310 =
    | Foo of Foo5309
    | Bar

[<RequireQualifiedAccess>]
module Foo5310 =
    let foo: Foo5310 = Foo5310.Foo Foo5309.foo

    let tryGetFoo (foo: Foo5310) : Foo5309 option =
        match foo with
        | Foo5310.Foo foo -> Some foo
        | Foo5310.Bar -> None
