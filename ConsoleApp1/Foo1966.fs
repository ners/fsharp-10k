namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1966 =
    | Foo of Foo1965
    | Bar

[<RequireQualifiedAccess>]
module Foo1966 =
    let foo: Foo1966 = Foo1966.Foo Foo1965.foo

    let tryGetFoo (foo: Foo1966) : Foo1965 option =
        match foo with
        | Foo1966.Foo foo -> Some foo
        | Foo1966.Bar -> None
