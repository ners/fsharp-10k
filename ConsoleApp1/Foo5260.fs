namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5260 =
    | Foo of Foo5259
    | Bar

[<RequireQualifiedAccess>]
module Foo5260 =
    let foo: Foo5260 = Foo5260.Foo Foo5259.foo

    let tryGetFoo (foo: Foo5260) : Foo5259 option =
        match foo with
        | Foo5260.Foo foo -> Some foo
        | Foo5260.Bar -> None
