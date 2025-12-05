namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1970 =
    | Foo of Foo1969
    | Bar

[<RequireQualifiedAccess>]
module Foo1970 =
    let foo: Foo1970 = Foo1970.Foo Foo1969.foo

    let tryGetFoo (foo: Foo1970) : Foo1969 option =
        match foo with
        | Foo1970.Foo foo -> Some foo
        | Foo1970.Bar -> None
