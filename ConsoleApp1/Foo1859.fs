namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1859 =
    | Foo of Foo1858
    | Bar

[<RequireQualifiedAccess>]
module Foo1859 =
    let foo: Foo1859 = Foo1859.Foo Foo1858.foo

    let tryGetFoo (foo: Foo1859) : Foo1858 option =
        match foo with
        | Foo1859.Foo foo -> Some foo
        | Foo1859.Bar -> None
