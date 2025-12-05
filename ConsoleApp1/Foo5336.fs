namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5336 =
    | Foo of Foo5335
    | Bar

[<RequireQualifiedAccess>]
module Foo5336 =
    let foo: Foo5336 = Foo5336.Foo Foo5335.foo

    let tryGetFoo (foo: Foo5336) : Foo5335 option =
        match foo with
        | Foo5336.Foo foo -> Some foo
        | Foo5336.Bar -> None
