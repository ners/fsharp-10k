namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo964 =
    | Foo of Foo963
    | Bar

[<RequireQualifiedAccess>]
module Foo964 =
    let foo: Foo964 = Foo964.Foo Foo963.foo

    let tryGetFoo (foo: Foo964) : Foo963 option =
        match foo with
        | Foo964.Foo foo -> Some foo
        | Foo964.Bar -> None
