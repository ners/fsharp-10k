namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5699 =
    | Foo of Foo5698
    | Bar

[<RequireQualifiedAccess>]
module Foo5699 =
    let foo: Foo5699 = Foo5699.Foo Foo5698.foo

    let tryGetFoo (foo: Foo5699) : Foo5698 option =
        match foo with
        | Foo5699.Foo foo -> Some foo
        | Foo5699.Bar -> None
