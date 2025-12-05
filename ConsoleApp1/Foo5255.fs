namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5255 =
    | Foo of Foo5254
    | Bar

[<RequireQualifiedAccess>]
module Foo5255 =
    let foo: Foo5255 = Foo5255.Foo Foo5254.foo

    let tryGetFoo (foo: Foo5255) : Foo5254 option =
        match foo with
        | Foo5255.Foo foo -> Some foo
        | Foo5255.Bar -> None
