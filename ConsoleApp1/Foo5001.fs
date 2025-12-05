namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5001 =
    | Foo of Foo5000
    | Bar

[<RequireQualifiedAccess>]
module Foo5001 =
    let foo: Foo5001 = Foo5001.Foo Foo5000.foo

    let tryGetFoo (foo: Foo5001) : Foo5000 option =
        match foo with
        | Foo5001.Foo foo -> Some foo
        | Foo5001.Bar -> None
