namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2735 =
    | Foo of Foo2734
    | Bar

[<RequireQualifiedAccess>]
module Foo2735 =
    let foo: Foo2735 = Foo2735.Foo Foo2734.foo

    let tryGetFoo (foo: Foo2735) : Foo2734 option =
        match foo with
        | Foo2735.Foo foo -> Some foo
        | Foo2735.Bar -> None
