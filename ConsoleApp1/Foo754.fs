namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo754 =
    | Foo of Foo753
    | Bar

[<RequireQualifiedAccess>]
module Foo754 =
    let foo: Foo754 = Foo754.Foo Foo753.foo

    let tryGetFoo (foo: Foo754) : Foo753 option =
        match foo with
        | Foo754.Foo foo -> Some foo
        | Foo754.Bar -> None
