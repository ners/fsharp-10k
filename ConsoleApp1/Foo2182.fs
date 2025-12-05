namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2182 =
    | Foo of Foo2181
    | Bar

[<RequireQualifiedAccess>]
module Foo2182 =
    let foo: Foo2182 = Foo2182.Foo Foo2181.foo

    let tryGetFoo (foo: Foo2182) : Foo2181 option =
        match foo with
        | Foo2182.Foo foo -> Some foo
        | Foo2182.Bar -> None
