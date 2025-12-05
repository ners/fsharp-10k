namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1055 =
    | Foo of Foo1054
    | Bar

[<RequireQualifiedAccess>]
module Foo1055 =
    let foo: Foo1055 = Foo1055.Foo Foo1054.foo

    let tryGetFoo (foo: Foo1055) : Foo1054 option =
        match foo with
        | Foo1055.Foo foo -> Some foo
        | Foo1055.Bar -> None
