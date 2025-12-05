namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1044 =
    | Foo of Foo1043
    | Bar

[<RequireQualifiedAccess>]
module Foo1044 =
    let foo: Foo1044 = Foo1044.Foo Foo1043.foo

    let tryGetFoo (foo: Foo1044) : Foo1043 option =
        match foo with
        | Foo1044.Foo foo -> Some foo
        | Foo1044.Bar -> None
