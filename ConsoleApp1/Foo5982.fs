namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5982 =
    | Foo of Foo5981
    | Bar

[<RequireQualifiedAccess>]
module Foo5982 =
    let foo: Foo5982 = Foo5982.Foo Foo5981.foo

    let tryGetFoo (foo: Foo5982) : Foo5981 option =
        match foo with
        | Foo5982.Foo foo -> Some foo
        | Foo5982.Bar -> None
