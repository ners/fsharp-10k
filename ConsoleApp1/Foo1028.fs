namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1028 =
    | Foo of Foo1027
    | Bar

[<RequireQualifiedAccess>]
module Foo1028 =
    let foo: Foo1028 = Foo1028.Foo Foo1027.foo

    let tryGetFoo (foo: Foo1028) : Foo1027 option =
        match foo with
        | Foo1028.Foo foo -> Some foo
        | Foo1028.Bar -> None
