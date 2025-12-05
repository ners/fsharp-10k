namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5963 =
    | Foo of Foo5962
    | Bar

[<RequireQualifiedAccess>]
module Foo5963 =
    let foo: Foo5963 = Foo5963.Foo Foo5962.foo

    let tryGetFoo (foo: Foo5963) : Foo5962 option =
        match foo with
        | Foo5963.Foo foo -> Some foo
        | Foo5963.Bar -> None
