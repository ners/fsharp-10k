namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5848 =
    | Foo of Foo5847
    | Bar

[<RequireQualifiedAccess>]
module Foo5848 =
    let foo: Foo5848 = Foo5848.Foo Foo5847.foo

    let tryGetFoo (foo: Foo5848) : Foo5847 option =
        match foo with
        | Foo5848.Foo foo -> Some foo
        | Foo5848.Bar -> None
