namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5238 =
    | Foo of Foo5237
    | Bar

[<RequireQualifiedAccess>]
module Foo5238 =
    let foo: Foo5238 = Foo5238.Foo Foo5237.foo

    let tryGetFoo (foo: Foo5238) : Foo5237 option =
        match foo with
        | Foo5238.Foo foo -> Some foo
        | Foo5238.Bar -> None
