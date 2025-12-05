namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1170 =
    | Foo of Foo1169
    | Bar

[<RequireQualifiedAccess>]
module Foo1170 =
    let foo: Foo1170 = Foo1170.Foo Foo1169.foo

    let tryGetFoo (foo: Foo1170) : Foo1169 option =
        match foo with
        | Foo1170.Foo foo -> Some foo
        | Foo1170.Bar -> None
