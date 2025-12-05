namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1148 =
    | Foo of Foo1147
    | Bar

[<RequireQualifiedAccess>]
module Foo1148 =
    let foo: Foo1148 = Foo1148.Foo Foo1147.foo

    let tryGetFoo (foo: Foo1148) : Foo1147 option =
        match foo with
        | Foo1148.Foo foo -> Some foo
        | Foo1148.Bar -> None
