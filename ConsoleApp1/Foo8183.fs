namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8183 =
    | Foo of Foo8182
    | Bar

[<RequireQualifiedAccess>]
module Foo8183 =
    let foo: Foo8183 = Foo8183.Foo Foo8182.foo

    let tryGetFoo (foo: Foo8183) : Foo8182 option =
        match foo with
        | Foo8183.Foo foo -> Some foo
        | Foo8183.Bar -> None
