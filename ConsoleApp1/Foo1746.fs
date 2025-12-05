namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1746 =
    | Foo of Foo1745
    | Bar

[<RequireQualifiedAccess>]
module Foo1746 =
    let foo: Foo1746 = Foo1746.Foo Foo1745.foo

    let tryGetFoo (foo: Foo1746) : Foo1745 option =
        match foo with
        | Foo1746.Foo foo -> Some foo
        | Foo1746.Bar -> None
