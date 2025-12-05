namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8962 =
    | Foo of Foo8961
    | Bar

[<RequireQualifiedAccess>]
module Foo8962 =
    let foo: Foo8962 = Foo8962.Foo Foo8961.foo

    let tryGetFoo (foo: Foo8962) : Foo8961 option =
        match foo with
        | Foo8962.Foo foo -> Some foo
        | Foo8962.Bar -> None
