namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2054 =
    | Foo of Foo2053
    | Bar

[<RequireQualifiedAccess>]
module Foo2054 =
    let foo: Foo2054 = Foo2054.Foo Foo2053.foo

    let tryGetFoo (foo: Foo2054) : Foo2053 option =
        match foo with
        | Foo2054.Foo foo -> Some foo
        | Foo2054.Bar -> None
