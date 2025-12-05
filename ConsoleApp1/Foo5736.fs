namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5736 =
    | Foo of Foo5735
    | Bar

[<RequireQualifiedAccess>]
module Foo5736 =
    let foo: Foo5736 = Foo5736.Foo Foo5735.foo

    let tryGetFoo (foo: Foo5736) : Foo5735 option =
        match foo with
        | Foo5736.Foo foo -> Some foo
        | Foo5736.Bar -> None
