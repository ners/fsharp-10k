namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6054 =
    | Foo of Foo6053
    | Bar

[<RequireQualifiedAccess>]
module Foo6054 =
    let foo: Foo6054 = Foo6054.Foo Foo6053.foo

    let tryGetFoo (foo: Foo6054) : Foo6053 option =
        match foo with
        | Foo6054.Foo foo -> Some foo
        | Foo6054.Bar -> None
