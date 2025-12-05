namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2163 =
    | Foo of Foo2162
    | Bar

[<RequireQualifiedAccess>]
module Foo2163 =
    let foo: Foo2163 = Foo2163.Foo Foo2162.foo

    let tryGetFoo (foo: Foo2163) : Foo2162 option =
        match foo with
        | Foo2163.Foo foo -> Some foo
        | Foo2163.Bar -> None
