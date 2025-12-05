namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1957 =
    | Foo of Foo1956
    | Bar

[<RequireQualifiedAccess>]
module Foo1957 =
    let foo: Foo1957 = Foo1957.Foo Foo1956.foo

    let tryGetFoo (foo: Foo1957) : Foo1956 option =
        match foo with
        | Foo1957.Foo foo -> Some foo
        | Foo1957.Bar -> None
