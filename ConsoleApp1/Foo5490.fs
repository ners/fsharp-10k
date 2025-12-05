namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5490 =
    | Foo of Foo5489
    | Bar

[<RequireQualifiedAccess>]
module Foo5490 =
    let foo: Foo5490 = Foo5490.Foo Foo5489.foo

    let tryGetFoo (foo: Foo5490) : Foo5489 option =
        match foo with
        | Foo5490.Foo foo -> Some foo
        | Foo5490.Bar -> None
