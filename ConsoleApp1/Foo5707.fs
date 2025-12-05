namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5707 =
    | Foo of Foo5706
    | Bar

[<RequireQualifiedAccess>]
module Foo5707 =
    let foo: Foo5707 = Foo5707.Foo Foo5706.foo

    let tryGetFoo (foo: Foo5707) : Foo5706 option =
        match foo with
        | Foo5707.Foo foo -> Some foo
        | Foo5707.Bar -> None
