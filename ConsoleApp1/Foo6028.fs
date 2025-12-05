namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6028 =
    | Foo of Foo6027
    | Bar

[<RequireQualifiedAccess>]
module Foo6028 =
    let foo: Foo6028 = Foo6028.Foo Foo6027.foo

    let tryGetFoo (foo: Foo6028) : Foo6027 option =
        match foo with
        | Foo6028.Foo foo -> Some foo
        | Foo6028.Bar -> None
