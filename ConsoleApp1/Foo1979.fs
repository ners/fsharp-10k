namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1979 =
    | Foo of Foo1978
    | Bar

[<RequireQualifiedAccess>]
module Foo1979 =
    let foo: Foo1979 = Foo1979.Foo Foo1978.foo

    let tryGetFoo (foo: Foo1979) : Foo1978 option =
        match foo with
        | Foo1979.Foo foo -> Some foo
        | Foo1979.Bar -> None
