namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8963 =
    | Foo of Foo8962
    | Bar

[<RequireQualifiedAccess>]
module Foo8963 =
    let foo: Foo8963 = Foo8963.Foo Foo8962.foo

    let tryGetFoo (foo: Foo8963) : Foo8962 option =
        match foo with
        | Foo8963.Foo foo -> Some foo
        | Foo8963.Bar -> None
