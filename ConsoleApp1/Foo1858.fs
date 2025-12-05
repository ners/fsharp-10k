namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1858 =
    | Foo of Foo1857
    | Bar

[<RequireQualifiedAccess>]
module Foo1858 =
    let foo: Foo1858 = Foo1858.Foo Foo1857.foo

    let tryGetFoo (foo: Foo1858) : Foo1857 option =
        match foo with
        | Foo1858.Foo foo -> Some foo
        | Foo1858.Bar -> None
