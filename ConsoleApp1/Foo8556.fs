namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8556 =
    | Foo of Foo8555
    | Bar

[<RequireQualifiedAccess>]
module Foo8556 =
    let foo: Foo8556 = Foo8556.Foo Foo8555.foo

    let tryGetFoo (foo: Foo8556) : Foo8555 option =
        match foo with
        | Foo8556.Foo foo -> Some foo
        | Foo8556.Bar -> None
