namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1171 =
    | Foo of Foo1170
    | Bar

[<RequireQualifiedAccess>]
module Foo1171 =
    let foo: Foo1171 = Foo1171.Foo Foo1170.foo

    let tryGetFoo (foo: Foo1171) : Foo1170 option =
        match foo with
        | Foo1171.Foo foo -> Some foo
        | Foo1171.Bar -> None
