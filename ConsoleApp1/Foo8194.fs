namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8194 =
    | Foo of Foo8193
    | Bar

[<RequireQualifiedAccess>]
module Foo8194 =
    let foo: Foo8194 = Foo8194.Foo Foo8193.foo

    let tryGetFoo (foo: Foo8194) : Foo8193 option =
        match foo with
        | Foo8194.Foo foo -> Some foo
        | Foo8194.Bar -> None
