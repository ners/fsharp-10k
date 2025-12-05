namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8287 =
    | Foo of Foo8286
    | Bar

[<RequireQualifiedAccess>]
module Foo8287 =
    let foo: Foo8287 = Foo8287.Foo Foo8286.foo

    let tryGetFoo (foo: Foo8287) : Foo8286 option =
        match foo with
        | Foo8287.Foo foo -> Some foo
        | Foo8287.Bar -> None
