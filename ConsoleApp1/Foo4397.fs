namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4397 =
    | Foo of Foo4396
    | Bar

[<RequireQualifiedAccess>]
module Foo4397 =
    let foo: Foo4397 = Foo4397.Foo Foo4396.foo

    let tryGetFoo (foo: Foo4397) : Foo4396 option =
        match foo with
        | Foo4397.Foo foo -> Some foo
        | Foo4397.Bar -> None
