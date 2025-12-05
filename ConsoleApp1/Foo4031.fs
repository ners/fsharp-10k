namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4031 =
    | Foo of Foo4030
    | Bar

[<RequireQualifiedAccess>]
module Foo4031 =
    let foo: Foo4031 = Foo4031.Foo Foo4030.foo

    let tryGetFoo (foo: Foo4031) : Foo4030 option =
        match foo with
        | Foo4031.Foo foo -> Some foo
        | Foo4031.Bar -> None
