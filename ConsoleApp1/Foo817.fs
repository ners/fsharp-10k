namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo817 =
    | Foo of Foo816
    | Bar

[<RequireQualifiedAccess>]
module Foo817 =
    let foo: Foo817 = Foo817.Foo Foo816.foo

    let tryGetFoo (foo: Foo817) : Foo816 option =
        match foo with
        | Foo817.Foo foo -> Some foo
        | Foo817.Bar -> None
