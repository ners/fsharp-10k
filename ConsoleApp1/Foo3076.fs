namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3076 =
    | Foo of Foo3075
    | Bar

[<RequireQualifiedAccess>]
module Foo3076 =
    let foo: Foo3076 = Foo3076.Foo Foo3075.foo

    let tryGetFoo (foo: Foo3076) : Foo3075 option =
        match foo with
        | Foo3076.Foo foo -> Some foo
        | Foo3076.Bar -> None
