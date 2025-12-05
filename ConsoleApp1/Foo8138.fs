namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8138 =
    | Foo of Foo8137
    | Bar

[<RequireQualifiedAccess>]
module Foo8138 =
    let foo: Foo8138 = Foo8138.Foo Foo8137.foo

    let tryGetFoo (foo: Foo8138) : Foo8137 option =
        match foo with
        | Foo8138.Foo foo -> Some foo
        | Foo8138.Bar -> None
