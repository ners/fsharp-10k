namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8789 =
    | Foo of Foo8788
    | Bar

[<RequireQualifiedAccess>]
module Foo8789 =
    let foo: Foo8789 = Foo8789.Foo Foo8788.foo

    let tryGetFoo (foo: Foo8789) : Foo8788 option =
        match foo with
        | Foo8789.Foo foo -> Some foo
        | Foo8789.Bar -> None
