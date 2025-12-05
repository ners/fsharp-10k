namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5004 =
    | Foo of Foo5003
    | Bar

[<RequireQualifiedAccess>]
module Foo5004 =
    let foo: Foo5004 = Foo5004.Foo Foo5003.foo

    let tryGetFoo (foo: Foo5004) : Foo5003 option =
        match foo with
        | Foo5004.Foo foo -> Some foo
        | Foo5004.Bar -> None
