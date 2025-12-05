namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5778 =
    | Foo of Foo5777
    | Bar

[<RequireQualifiedAccess>]
module Foo5778 =
    let foo: Foo5778 = Foo5778.Foo Foo5777.foo

    let tryGetFoo (foo: Foo5778) : Foo5777 option =
        match foo with
        | Foo5778.Foo foo -> Some foo
        | Foo5778.Bar -> None
