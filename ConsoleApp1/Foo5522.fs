namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5522 =
    | Foo of Foo5521
    | Bar

[<RequireQualifiedAccess>]
module Foo5522 =
    let foo: Foo5522 = Foo5522.Foo Foo5521.foo

    let tryGetFoo (foo: Foo5522) : Foo5521 option =
        match foo with
        | Foo5522.Foo foo -> Some foo
        | Foo5522.Bar -> None
