namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8229 =
    | Foo of Foo8228
    | Bar

[<RequireQualifiedAccess>]
module Foo8229 =
    let foo: Foo8229 = Foo8229.Foo Foo8228.foo

    let tryGetFoo (foo: Foo8229) : Foo8228 option =
        match foo with
        | Foo8229.Foo foo -> Some foo
        | Foo8229.Bar -> None
