namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1152 =
    | Foo of Foo1151
    | Bar

[<RequireQualifiedAccess>]
module Foo1152 =
    let foo: Foo1152 = Foo1152.Foo Foo1151.foo

    let tryGetFoo (foo: Foo1152) : Foo1151 option =
        match foo with
        | Foo1152.Foo foo -> Some foo
        | Foo1152.Bar -> None
