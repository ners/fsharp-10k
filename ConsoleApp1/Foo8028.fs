namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8028 =
    | Foo of Foo8027
    | Bar

[<RequireQualifiedAccess>]
module Foo8028 =
    let foo: Foo8028 = Foo8028.Foo Foo8027.foo

    let tryGetFoo (foo: Foo8028) : Foo8027 option =
        match foo with
        | Foo8028.Foo foo -> Some foo
        | Foo8028.Bar -> None
