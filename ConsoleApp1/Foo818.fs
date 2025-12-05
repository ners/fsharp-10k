namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo818 =
    | Foo of Foo817
    | Bar

[<RequireQualifiedAccess>]
module Foo818 =
    let foo: Foo818 = Foo818.Foo Foo817.foo

    let tryGetFoo (foo: Foo818) : Foo817 option =
        match foo with
        | Foo818.Foo foo -> Some foo
        | Foo818.Bar -> None
