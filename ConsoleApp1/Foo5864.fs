namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5864 =
    | Foo of Foo5863
    | Bar

[<RequireQualifiedAccess>]
module Foo5864 =
    let foo: Foo5864 = Foo5864.Foo Foo5863.foo

    let tryGetFoo (foo: Foo5864) : Foo5863 option =
        match foo with
        | Foo5864.Foo foo -> Some foo
        | Foo5864.Bar -> None
