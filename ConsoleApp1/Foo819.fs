namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo819 =
    | Foo of Foo818
    | Bar

[<RequireQualifiedAccess>]
module Foo819 =
    let foo: Foo819 = Foo819.Foo Foo818.foo

    let tryGetFoo (foo: Foo819) : Foo818 option =
        match foo with
        | Foo819.Foo foo -> Some foo
        | Foo819.Bar -> None
