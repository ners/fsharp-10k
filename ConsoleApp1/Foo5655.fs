namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5655 =
    | Foo of Foo5654
    | Bar

[<RequireQualifiedAccess>]
module Foo5655 =
    let foo: Foo5655 = Foo5655.Foo Foo5654.foo

    let tryGetFoo (foo: Foo5655) : Foo5654 option =
        match foo with
        | Foo5655.Foo foo -> Some foo
        | Foo5655.Bar -> None
