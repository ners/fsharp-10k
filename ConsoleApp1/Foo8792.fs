namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8792 =
    | Foo of Foo8791
    | Bar

[<RequireQualifiedAccess>]
module Foo8792 =
    let foo: Foo8792 = Foo8792.Foo Foo8791.foo

    let tryGetFoo (foo: Foo8792) : Foo8791 option =
        match foo with
        | Foo8792.Foo foo -> Some foo
        | Foo8792.Bar -> None
