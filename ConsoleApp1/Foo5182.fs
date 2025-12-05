namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5182 =
    | Foo of Foo5181
    | Bar

[<RequireQualifiedAccess>]
module Foo5182 =
    let foo: Foo5182 = Foo5182.Foo Foo5181.foo

    let tryGetFoo (foo: Foo5182) : Foo5181 option =
        match foo with
        | Foo5182.Foo foo -> Some foo
        | Foo5182.Bar -> None
