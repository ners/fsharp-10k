namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8150 =
    | Foo of Foo8149
    | Bar

[<RequireQualifiedAccess>]
module Foo8150 =
    let foo: Foo8150 = Foo8150.Foo Foo8149.foo

    let tryGetFoo (foo: Foo8150) : Foo8149 option =
        match foo with
        | Foo8150.Foo foo -> Some foo
        | Foo8150.Bar -> None
