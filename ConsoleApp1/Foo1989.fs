namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1989 =
    | Foo of Foo1988
    | Bar

[<RequireQualifiedAccess>]
module Foo1989 =
    let foo: Foo1989 = Foo1989.Foo Foo1988.foo

    let tryGetFoo (foo: Foo1989) : Foo1988 option =
        match foo with
        | Foo1989.Foo foo -> Some foo
        | Foo1989.Bar -> None
