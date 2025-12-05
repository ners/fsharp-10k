namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1853 =
    | Foo of Foo1852
    | Bar

[<RequireQualifiedAccess>]
module Foo1853 =
    let foo: Foo1853 = Foo1853.Foo Foo1852.foo

    let tryGetFoo (foo: Foo1853) : Foo1852 option =
        match foo with
        | Foo1853.Foo foo -> Some foo
        | Foo1853.Bar -> None
