namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8626 =
    | Foo of Foo8625
    | Bar

[<RequireQualifiedAccess>]
module Foo8626 =
    let foo: Foo8626 = Foo8626.Foo Foo8625.foo

    let tryGetFoo (foo: Foo8626) : Foo8625 option =
        match foo with
        | Foo8626.Foo foo -> Some foo
        | Foo8626.Bar -> None
