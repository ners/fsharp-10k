namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4819 =
    | Foo of Foo4818
    | Bar

[<RequireQualifiedAccess>]
module Foo4819 =
    let foo: Foo4819 = Foo4819.Foo Foo4818.foo

    let tryGetFoo (foo: Foo4819) : Foo4818 option =
        match foo with
        | Foo4819.Foo foo -> Some foo
        | Foo4819.Bar -> None
