namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2028 =
    | Foo of Foo2027
    | Bar

[<RequireQualifiedAccess>]
module Foo2028 =
    let foo: Foo2028 = Foo2028.Foo Foo2027.foo

    let tryGetFoo (foo: Foo2028) : Foo2027 option =
        match foo with
        | Foo2028.Foo foo -> Some foo
        | Foo2028.Bar -> None
