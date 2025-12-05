namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1852 =
    | Foo of Foo1851
    | Bar

[<RequireQualifiedAccess>]
module Foo1852 =
    let foo: Foo1852 = Foo1852.Foo Foo1851.foo

    let tryGetFoo (foo: Foo1852) : Foo1851 option =
        match foo with
        | Foo1852.Foo foo -> Some foo
        | Foo1852.Bar -> None
