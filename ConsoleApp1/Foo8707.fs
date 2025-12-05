namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8707 =
    | Foo of Foo8706
    | Bar

[<RequireQualifiedAccess>]
module Foo8707 =
    let foo: Foo8707 = Foo8707.Foo Foo8706.foo

    let tryGetFoo (foo: Foo8707) : Foo8706 option =
        match foo with
        | Foo8707.Foo foo -> Some foo
        | Foo8707.Bar -> None
