namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8193 =
    | Foo of Foo8192
    | Bar

[<RequireQualifiedAccess>]
module Foo8193 =
    let foo: Foo8193 = Foo8193.Foo Foo8192.foo

    let tryGetFoo (foo: Foo8193) : Foo8192 option =
        match foo with
        | Foo8193.Foo foo -> Some foo
        | Foo8193.Bar -> None
