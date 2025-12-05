namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8139 =
    | Foo of Foo8138
    | Bar

[<RequireQualifiedAccess>]
module Foo8139 =
    let foo: Foo8139 = Foo8139.Foo Foo8138.foo

    let tryGetFoo (foo: Foo8139) : Foo8138 option =
        match foo with
        | Foo8139.Foo foo -> Some foo
        | Foo8139.Bar -> None
