namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8151 =
    | Foo of Foo8150
    | Bar

[<RequireQualifiedAccess>]
module Foo8151 =
    let foo: Foo8151 = Foo8151.Foo Foo8150.foo

    let tryGetFoo (foo: Foo8151) : Foo8150 option =
        match foo with
        | Foo8151.Foo foo -> Some foo
        | Foo8151.Bar -> None
