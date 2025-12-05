namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1874 =
    | Foo of Foo1873
    | Bar

[<RequireQualifiedAccess>]
module Foo1874 =
    let foo: Foo1874 = Foo1874.Foo Foo1873.foo

    let tryGetFoo (foo: Foo1874) : Foo1873 option =
        match foo with
        | Foo1874.Foo foo -> Some foo
        | Foo1874.Bar -> None
