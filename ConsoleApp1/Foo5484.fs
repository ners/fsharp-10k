namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5484 =
    | Foo of Foo5483
    | Bar

[<RequireQualifiedAccess>]
module Foo5484 =
    let foo: Foo5484 = Foo5484.Foo Foo5483.foo

    let tryGetFoo (foo: Foo5484) : Foo5483 option =
        match foo with
        | Foo5484.Foo foo -> Some foo
        | Foo5484.Bar -> None
