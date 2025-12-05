namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8641 =
    | Foo of Foo8640
    | Bar

[<RequireQualifiedAccess>]
module Foo8641 =
    let foo: Foo8641 = Foo8641.Foo Foo8640.foo

    let tryGetFoo (foo: Foo8641) : Foo8640 option =
        match foo with
        | Foo8641.Foo foo -> Some foo
        | Foo8641.Bar -> None
