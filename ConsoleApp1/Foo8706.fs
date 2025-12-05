namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8706 =
    | Foo of Foo8705
    | Bar

[<RequireQualifiedAccess>]
module Foo8706 =
    let foo: Foo8706 = Foo8706.Foo Foo8705.foo

    let tryGetFoo (foo: Foo8706) : Foo8705 option =
        match foo with
        | Foo8706.Foo foo -> Some foo
        | Foo8706.Bar -> None
