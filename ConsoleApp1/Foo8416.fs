namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8416 =
    | Foo of Foo8415
    | Bar

[<RequireQualifiedAccess>]
module Foo8416 =
    let foo: Foo8416 = Foo8416.Foo Foo8415.foo

    let tryGetFoo (foo: Foo8416) : Foo8415 option =
        match foo with
        | Foo8416.Foo foo -> Some foo
        | Foo8416.Bar -> None
