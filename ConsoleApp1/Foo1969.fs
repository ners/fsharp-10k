namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1969 =
    | Foo of Foo1968
    | Bar

[<RequireQualifiedAccess>]
module Foo1969 =
    let foo: Foo1969 = Foo1969.Foo Foo1968.foo

    let tryGetFoo (foo: Foo1969) : Foo1968 option =
        match foo with
        | Foo1969.Foo foo -> Some foo
        | Foo1969.Bar -> None
