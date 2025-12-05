namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5015 =
    | Foo of Foo5014
    | Bar

[<RequireQualifiedAccess>]
module Foo5015 =
    let foo: Foo5015 = Foo5015.Foo Foo5014.foo

    let tryGetFoo (foo: Foo5015) : Foo5014 option =
        match foo with
        | Foo5015.Foo foo -> Some foo
        | Foo5015.Bar -> None
