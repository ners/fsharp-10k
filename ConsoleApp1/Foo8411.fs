namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8411 =
    | Foo of Foo8410
    | Bar

[<RequireQualifiedAccess>]
module Foo8411 =
    let foo: Foo8411 = Foo8411.Foo Foo8410.foo

    let tryGetFoo (foo: Foo8411) : Foo8410 option =
        match foo with
        | Foo8411.Foo foo -> Some foo
        | Foo8411.Bar -> None
