namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo129 =
    | Foo of Foo128
    | Bar

[<RequireQualifiedAccess>]
module Foo129 =
    let foo: Foo129 = Foo129.Foo Foo128.foo

    let tryGetFoo (foo: Foo129) : Foo128 option =
        match foo with
        | Foo129.Foo foo -> Some foo
        | Foo129.Bar -> None
