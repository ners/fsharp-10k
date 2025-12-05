namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9064 =
    | Foo of Foo9063
    | Bar

[<RequireQualifiedAccess>]
module Foo9064 =
    let foo: Foo9064 = Foo9064.Foo Foo9063.foo

    let tryGetFoo (foo: Foo9064) : Foo9063 option =
        match foo with
        | Foo9064.Foo foo -> Some foo
        | Foo9064.Bar -> None
