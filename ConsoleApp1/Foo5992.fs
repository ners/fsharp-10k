namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5992 =
    | Foo of Foo5991
    | Bar

[<RequireQualifiedAccess>]
module Foo5992 =
    let foo: Foo5992 = Foo5992.Foo Foo5991.foo

    let tryGetFoo (foo: Foo5992) : Foo5991 option =
        match foo with
        | Foo5992.Foo foo -> Some foo
        | Foo5992.Bar -> None
