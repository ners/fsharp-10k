namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8044 =
    | Foo of Foo8043
    | Bar

[<RequireQualifiedAccess>]
module Foo8044 =
    let foo: Foo8044 = Foo8044.Foo Foo8043.foo

    let tryGetFoo (foo: Foo8044) : Foo8043 option =
        match foo with
        | Foo8044.Foo foo -> Some foo
        | Foo8044.Bar -> None
