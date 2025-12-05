namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5991 =
    | Foo of Foo5990
    | Bar

[<RequireQualifiedAccess>]
module Foo5991 =
    let foo: Foo5991 = Foo5991.Foo Foo5990.foo

    let tryGetFoo (foo: Foo5991) : Foo5990 option =
        match foo with
        | Foo5991.Foo foo -> Some foo
        | Foo5991.Bar -> None
