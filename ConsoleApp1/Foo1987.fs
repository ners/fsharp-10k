namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1987 =
    | Foo of Foo1986
    | Bar

[<RequireQualifiedAccess>]
module Foo1987 =
    let foo: Foo1987 = Foo1987.Foo Foo1986.foo

    let tryGetFoo (foo: Foo1987) : Foo1986 option =
        match foo with
        | Foo1987.Foo foo -> Some foo
        | Foo1987.Bar -> None
