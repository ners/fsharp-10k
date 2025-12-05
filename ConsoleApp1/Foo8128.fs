namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8128 =
    | Foo of Foo8127
    | Bar

[<RequireQualifiedAccess>]
module Foo8128 =
    let foo: Foo8128 = Foo8128.Foo Foo8127.foo

    let tryGetFoo (foo: Foo8128) : Foo8127 option =
        match foo with
        | Foo8128.Foo foo -> Some foo
        | Foo8128.Bar -> None
