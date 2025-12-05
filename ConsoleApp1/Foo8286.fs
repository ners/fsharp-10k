namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8286 =
    | Foo of Foo8285
    | Bar

[<RequireQualifiedAccess>]
module Foo8286 =
    let foo: Foo8286 = Foo8286.Foo Foo8285.foo

    let tryGetFoo (foo: Foo8286) : Foo8285 option =
        match foo with
        | Foo8286.Foo foo -> Some foo
        | Foo8286.Bar -> None
