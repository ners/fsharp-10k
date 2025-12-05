namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo895 =
    | Foo of Foo894
    | Bar

[<RequireQualifiedAccess>]
module Foo895 =
    let foo: Foo895 = Foo895.Foo Foo894.foo

    let tryGetFoo (foo: Foo895) : Foo894 option =
        match foo with
        | Foo895.Foo foo -> Some foo
        | Foo895.Bar -> None
