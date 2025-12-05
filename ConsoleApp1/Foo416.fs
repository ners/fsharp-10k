namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo416 =
    | Foo of Foo415
    | Bar

[<RequireQualifiedAccess>]
module Foo416 =
    let foo: Foo416 = Foo416.Foo Foo415.foo

    let tryGetFoo (foo: Foo416) : Foo415 option =
        match foo with
        | Foo416.Foo foo -> Some foo
        | Foo416.Bar -> None
