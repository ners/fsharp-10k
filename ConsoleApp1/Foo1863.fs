namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1863 =
    | Foo of Foo1862
    | Bar

[<RequireQualifiedAccess>]
module Foo1863 =
    let foo: Foo1863 = Foo1863.Foo Foo1862.foo

    let tryGetFoo (foo: Foo1863) : Foo1862 option =
        match foo with
        | Foo1863.Foo foo -> Some foo
        | Foo1863.Bar -> None
