namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8130 =
    | Foo of Foo8129
    | Bar

[<RequireQualifiedAccess>]
module Foo8130 =
    let foo: Foo8130 = Foo8130.Foo Foo8129.foo

    let tryGetFoo (foo: Foo8130) : Foo8129 option =
        match foo with
        | Foo8130.Foo foo -> Some foo
        | Foo8130.Bar -> None
