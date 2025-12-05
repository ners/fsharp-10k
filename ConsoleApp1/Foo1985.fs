namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1985 =
    | Foo of Foo1984
    | Bar

[<RequireQualifiedAccess>]
module Foo1985 =
    let foo: Foo1985 = Foo1985.Foo Foo1984.foo

    let tryGetFoo (foo: Foo1985) : Foo1984 option =
        match foo with
        | Foo1985.Foo foo -> Some foo
        | Foo1985.Bar -> None
