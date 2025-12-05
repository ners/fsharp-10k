namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8818 =
    | Foo of Foo8817
    | Bar

[<RequireQualifiedAccess>]
module Foo8818 =
    let foo: Foo8818 = Foo8818.Foo Foo8817.foo

    let tryGetFoo (foo: Foo8818) : Foo8817 option =
        match foo with
        | Foo8818.Foo foo -> Some foo
        | Foo8818.Bar -> None
