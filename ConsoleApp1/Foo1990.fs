namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1990 =
    | Foo of Foo1989
    | Bar

[<RequireQualifiedAccess>]
module Foo1990 =
    let foo: Foo1990 = Foo1990.Foo Foo1989.foo

    let tryGetFoo (foo: Foo1990) : Foo1989 option =
        match foo with
        | Foo1990.Foo foo -> Some foo
        | Foo1990.Bar -> None
