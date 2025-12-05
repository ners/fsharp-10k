namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5059 =
    | Foo of Foo5058
    | Bar

[<RequireQualifiedAccess>]
module Foo5059 =
    let foo: Foo5059 = Foo5059.Foo Foo5058.foo

    let tryGetFoo (foo: Foo5059) : Foo5058 option =
        match foo with
        | Foo5059.Foo foo -> Some foo
        | Foo5059.Bar -> None
