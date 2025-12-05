namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8473 =
    | Foo of Foo8472
    | Bar

[<RequireQualifiedAccess>]
module Foo8473 =
    let foo: Foo8473 = Foo8473.Foo Foo8472.foo

    let tryGetFoo (foo: Foo8473) : Foo8472 option =
        match foo with
        | Foo8473.Foo foo -> Some foo
        | Foo8473.Bar -> None
