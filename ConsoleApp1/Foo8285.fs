namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8285 =
    | Foo of Foo8284
    | Bar

[<RequireQualifiedAccess>]
module Foo8285 =
    let foo: Foo8285 = Foo8285.Foo Foo8284.foo

    let tryGetFoo (foo: Foo8285) : Foo8284 option =
        match foo with
        | Foo8285.Foo foo -> Some foo
        | Foo8285.Bar -> None
