namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1978 =
    | Foo of Foo1977
    | Bar

[<RequireQualifiedAccess>]
module Foo1978 =
    let foo: Foo1978 = Foo1978.Foo Foo1977.foo

    let tryGetFoo (foo: Foo1978) : Foo1977 option =
        match foo with
        | Foo1978.Foo foo -> Some foo
        | Foo1978.Bar -> None
