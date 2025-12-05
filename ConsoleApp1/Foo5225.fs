namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5225 =
    | Foo of Foo5224
    | Bar

[<RequireQualifiedAccess>]
module Foo5225 =
    let foo: Foo5225 = Foo5225.Foo Foo5224.foo

    let tryGetFoo (foo: Foo5225) : Foo5224 option =
        match foo with
        | Foo5225.Foo foo -> Some foo
        | Foo5225.Bar -> None
