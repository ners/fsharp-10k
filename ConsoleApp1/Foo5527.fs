namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5527 =
    | Foo of Foo5526
    | Bar

[<RequireQualifiedAccess>]
module Foo5527 =
    let foo: Foo5527 = Foo5527.Foo Foo5526.foo

    let tryGetFoo (foo: Foo5527) : Foo5526 option =
        match foo with
        | Foo5527.Foo foo -> Some foo
        | Foo5527.Bar -> None
