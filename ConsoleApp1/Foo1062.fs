namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1062 =
    | Foo of Foo1061
    | Bar

[<RequireQualifiedAccess>]
module Foo1062 =
    let foo: Foo1062 = Foo1062.Foo Foo1061.foo

    let tryGetFoo (foo: Foo1062) : Foo1061 option =
        match foo with
        | Foo1062.Foo foo -> Some foo
        | Foo1062.Bar -> None
