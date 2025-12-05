namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5058 =
    | Foo of Foo5057
    | Bar

[<RequireQualifiedAccess>]
module Foo5058 =
    let foo: Foo5058 = Foo5058.Foo Foo5057.foo

    let tryGetFoo (foo: Foo5058) : Foo5057 option =
        match foo with
        | Foo5058.Foo foo -> Some foo
        | Foo5058.Bar -> None
