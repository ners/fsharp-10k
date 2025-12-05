namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5708 =
    | Foo of Foo5707
    | Bar

[<RequireQualifiedAccess>]
module Foo5708 =
    let foo: Foo5708 = Foo5708.Foo Foo5707.foo

    let tryGetFoo (foo: Foo5708) : Foo5707 option =
        match foo with
        | Foo5708.Foo foo -> Some foo
        | Foo5708.Bar -> None
