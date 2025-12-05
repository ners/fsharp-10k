namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo247 =
    | Foo of Foo246
    | Bar

[<RequireQualifiedAccess>]
module Foo247 =
    let foo: Foo247 = Foo247.Foo Foo246.foo

    let tryGetFoo (foo: Foo247) : Foo246 option =
        match foo with
        | Foo247.Foo foo -> Some foo
        | Foo247.Bar -> None
