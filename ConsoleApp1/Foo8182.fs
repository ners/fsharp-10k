namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8182 =
    | Foo of Foo8181
    | Bar

[<RequireQualifiedAccess>]
module Foo8182 =
    let foo: Foo8182 = Foo8182.Foo Foo8181.foo

    let tryGetFoo (foo: Foo8182) : Foo8181 option =
        match foo with
        | Foo8182.Foo foo -> Some foo
        | Foo8182.Bar -> None
