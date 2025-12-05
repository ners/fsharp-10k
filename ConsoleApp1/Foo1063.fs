namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1063 =
    | Foo of Foo1062
    | Bar

[<RequireQualifiedAccess>]
module Foo1063 =
    let foo: Foo1063 = Foo1063.Foo Foo1062.foo

    let tryGetFoo (foo: Foo1063) : Foo1062 option =
        match foo with
        | Foo1063.Foo foo -> Some foo
        | Foo1063.Bar -> None
