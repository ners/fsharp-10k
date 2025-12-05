namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5569 =
    | Foo of Foo5568
    | Bar

[<RequireQualifiedAccess>]
module Foo5569 =
    let foo: Foo5569 = Foo5569.Foo Foo5568.foo

    let tryGetFoo (foo: Foo5569) : Foo5568 option =
        match foo with
        | Foo5569.Foo foo -> Some foo
        | Foo5569.Bar -> None
