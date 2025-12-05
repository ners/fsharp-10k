namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1875 =
    | Foo of Foo1874
    | Bar

[<RequireQualifiedAccess>]
module Foo1875 =
    let foo: Foo1875 = Foo1875.Foo Foo1874.foo

    let tryGetFoo (foo: Foo1875) : Foo1874 option =
        match foo with
        | Foo1875.Foo foo -> Some foo
        | Foo1875.Bar -> None
