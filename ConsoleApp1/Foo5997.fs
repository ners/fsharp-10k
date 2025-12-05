namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5997 =
    | Foo of Foo5996
    | Bar

[<RequireQualifiedAccess>]
module Foo5997 =
    let foo: Foo5997 = Foo5997.Foo Foo5996.foo

    let tryGetFoo (foo: Foo5997) : Foo5996 option =
        match foo with
        | Foo5997.Foo foo -> Some foo
        | Foo5997.Bar -> None
