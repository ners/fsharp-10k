namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1918 =
    | Foo of Foo1917
    | Bar

[<RequireQualifiedAccess>]
module Foo1918 =
    let foo: Foo1918 = Foo1918.Foo Foo1917.foo

    let tryGetFoo (foo: Foo1918) : Foo1917 option =
        match foo with
        | Foo1918.Foo foo -> Some foo
        | Foo1918.Bar -> None
