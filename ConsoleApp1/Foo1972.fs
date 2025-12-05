namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1972 =
    | Foo of Foo1971
    | Bar

[<RequireQualifiedAccess>]
module Foo1972 =
    let foo: Foo1972 = Foo1972.Foo Foo1971.foo

    let tryGetFoo (foo: Foo1972) : Foo1971 option =
        match foo with
        | Foo1972.Foo foo -> Some foo
        | Foo1972.Bar -> None
