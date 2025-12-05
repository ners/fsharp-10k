namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8474 =
    | Foo of Foo8473
    | Bar

[<RequireQualifiedAccess>]
module Foo8474 =
    let foo: Foo8474 = Foo8474.Foo Foo8473.foo

    let tryGetFoo (foo: Foo8474) : Foo8473 option =
        match foo with
        | Foo8474.Foo foo -> Some foo
        | Foo8474.Bar -> None
