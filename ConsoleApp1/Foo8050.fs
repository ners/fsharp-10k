namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8050 =
    | Foo of Foo8049
    | Bar

[<RequireQualifiedAccess>]
module Foo8050 =
    let foo: Foo8050 = Foo8050.Foo Foo8049.foo

    let tryGetFoo (foo: Foo8050) : Foo8049 option =
        match foo with
        | Foo8050.Foo foo -> Some foo
        | Foo8050.Bar -> None
