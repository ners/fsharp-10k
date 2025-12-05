namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4130 =
    | Foo of Foo4129
    | Bar

[<RequireQualifiedAccess>]
module Foo4130 =
    let foo: Foo4130 = Foo4130.Foo Foo4129.foo

    let tryGetFoo (foo: Foo4130) : Foo4129 option =
        match foo with
        | Foo4130.Foo foo -> Some foo
        | Foo4130.Bar -> None
