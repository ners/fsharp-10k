namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3075 =
    | Foo of Foo3074
    | Bar

[<RequireQualifiedAccess>]
module Foo3075 =
    let foo: Foo3075 = Foo3075.Foo Foo3074.foo

    let tryGetFoo (foo: Foo3075) : Foo3074 option =
        match foo with
        | Foo3075.Foo foo -> Some foo
        | Foo3075.Bar -> None
