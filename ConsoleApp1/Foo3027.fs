namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3027 =
    | Foo of Foo3026
    | Bar

[<RequireQualifiedAccess>]
module Foo3027 =
    let foo: Foo3027 = Foo3027.Foo Foo3026.foo

    let tryGetFoo (foo: Foo3027) : Foo3026 option =
        match foo with
        | Foo3027.Foo foo -> Some foo
        | Foo3027.Bar -> None
