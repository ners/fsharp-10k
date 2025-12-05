namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9233 =
    | Foo of Foo9232
    | Bar

[<RequireQualifiedAccess>]
module Foo9233 =
    let foo: Foo9233 = Foo9233.Foo Foo9232.foo

    let tryGetFoo (foo: Foo9233) : Foo9232 option =
        match foo with
        | Foo9233.Foo foo -> Some foo
        | Foo9233.Bar -> None
