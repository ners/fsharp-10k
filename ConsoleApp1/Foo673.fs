namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo673 =
    | Foo of Foo672
    | Bar

[<RequireQualifiedAccess>]
module Foo673 =
    let foo: Foo673 = Foo673.Foo Foo672.foo

    let tryGetFoo (foo: Foo673) : Foo672 option =
        match foo with
        | Foo673.Foo foo -> Some foo
        | Foo673.Bar -> None
