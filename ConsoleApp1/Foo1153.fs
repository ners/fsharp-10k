namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1153 =
    | Foo of Foo1152
    | Bar

[<RequireQualifiedAccess>]
module Foo1153 =
    let foo: Foo1153 = Foo1153.Foo Foo1152.foo

    let tryGetFoo (foo: Foo1153) : Foo1152 option =
        match foo with
        | Foo1153.Foo foo -> Some foo
        | Foo1153.Bar -> None
