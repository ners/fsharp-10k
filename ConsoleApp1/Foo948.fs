namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo948 =
    | Foo of Foo947
    | Bar

[<RequireQualifiedAccess>]
module Foo948 =
    let foo: Foo948 = Foo948.Foo Foo947.foo

    let tryGetFoo (foo: Foo948) : Foo947 option =
        match foo with
        | Foo948.Foo foo -> Some foo
        | Foo948.Bar -> None
