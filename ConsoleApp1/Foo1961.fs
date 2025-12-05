namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1961 =
    | Foo of Foo1960
    | Bar

[<RequireQualifiedAccess>]
module Foo1961 =
    let foo: Foo1961 = Foo1961.Foo Foo1960.foo

    let tryGetFoo (foo: Foo1961) : Foo1960 option =
        match foo with
        | Foo1961.Foo foo -> Some foo
        | Foo1961.Bar -> None
