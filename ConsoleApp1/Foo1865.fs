namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1865 =
    | Foo of Foo1864
    | Bar

[<RequireQualifiedAccess>]
module Foo1865 =
    let foo: Foo1865 = Foo1865.Foo Foo1864.foo

    let tryGetFoo (foo: Foo1865) : Foo1864 option =
        match foo with
        | Foo1865.Foo foo -> Some foo
        | Foo1865.Bar -> None
