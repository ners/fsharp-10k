namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1976 =
    | Foo of Foo1975
    | Bar

[<RequireQualifiedAccess>]
module Foo1976 =
    let foo: Foo1976 = Foo1976.Foo Foo1975.foo

    let tryGetFoo (foo: Foo1976) : Foo1975 option =
        match foo with
        | Foo1976.Foo foo -> Some foo
        | Foo1976.Bar -> None
