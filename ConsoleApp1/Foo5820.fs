namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5820 =
    | Foo of Foo5819
    | Bar

[<RequireQualifiedAccess>]
module Foo5820 =
    let foo: Foo5820 = Foo5820.Foo Foo5819.foo

    let tryGetFoo (foo: Foo5820) : Foo5819 option =
        match foo with
        | Foo5820.Foo foo -> Some foo
        | Foo5820.Bar -> None
