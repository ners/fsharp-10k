namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5881 =
    | Foo of Foo5880
    | Bar

[<RequireQualifiedAccess>]
module Foo5881 =
    let foo: Foo5881 = Foo5881.Foo Foo5880.foo

    let tryGetFoo (foo: Foo5881) : Foo5880 option =
        match foo with
        | Foo5881.Foo foo -> Some foo
        | Foo5881.Bar -> None
