namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9028 =
    | Foo of Foo9027
    | Bar

[<RequireQualifiedAccess>]
module Foo9028 =
    let foo: Foo9028 = Foo9028.Foo Foo9027.foo

    let tryGetFoo (foo: Foo9028) : Foo9027 option =
        match foo with
        | Foo9028.Foo foo -> Some foo
        | Foo9028.Bar -> None
