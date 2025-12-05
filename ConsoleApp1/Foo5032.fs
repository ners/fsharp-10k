namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5032 =
    | Foo of Foo5031
    | Bar

[<RequireQualifiedAccess>]
module Foo5032 =
    let foo: Foo5032 = Foo5032.Foo Foo5031.foo

    let tryGetFoo (foo: Foo5032) : Foo5031 option =
        match foo with
        | Foo5032.Foo foo -> Some foo
        | Foo5032.Bar -> None
